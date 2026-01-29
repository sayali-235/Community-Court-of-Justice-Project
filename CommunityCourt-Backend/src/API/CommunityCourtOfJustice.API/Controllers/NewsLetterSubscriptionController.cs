using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAllAboutUsSections;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.UpdateQuickLink;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.AddSubscribe;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.UpdateNewsLetterSubscription;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Infrastructure.Mail;
using CommunityCourtOfJustice.Persistence.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsLetterSubscriptionController : ControllerBase
    {
        readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        readonly IMediator _mediator;
        readonly IEmailService _emailService;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILoggedInUserService _loggedInUserService;

        public NewsLetterSubscriptionController(INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IMediator mediator,IEmailService emailService, IServiceScopeFactory serviceScopeFactory, ILoggedInUserService loggedInUserService)
        {
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _mediator = mediator;
            _emailService = emailService;
            _serviceScopeFactory = serviceScopeFactory;
            _loggedInUserService = loggedInUserService;
        }

        [HttpPost]
        public async Task<IActionResult> SubscribeAsync(NewsLetterDto newsLetterDto)
        {
            var result = await _mediator.Send(new AddSubscribeCommand(newsLetterDto));

            if (result == "You are already subscribed.")
            {
                return Conflict(new { message = result });
            }

            // Send templated email in background task
            var placeholders = new Dictionary<string, string> { 
                { "EMAIL", newsLetterDto.Email },
                { "NAME", newsLetterDto.Name }
            };

            Task.Run(async () =>
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    // Get scoped services within the new scope
                    var scopedEmailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    try
                    {
                        await scopedEmailService.SendTemplatedEmailAsync(
                            newsLetterDto.Email,
                            "Thank you for subscribing!",
                            placeholders
                        );
                    }
                    catch (Exception ex)
                    {
                        // Log or handle the exception
                        Console.WriteLine($"Error sending email: {ex.Message}");
                    }
                }
            });

            return Ok(new { message = result });
        }

            [HttpPut]
            public async Task<IActionResult> UpdateNewsLetterSubscription(int newsLetterId, NewsLetterDto newsLetterDto)
            {
                var result = await _mediator.Send(new UpdateNewsLetterSubscriptionCommand(newsLetterId, newsLetterDto));
                return Ok(result);
            }

        [HttpDelete]
        public async Task<IActionResult> DeleteSubscriptionById(int subscriptionId) {
            var useridtesting = _loggedInUserService.UserId;
            var result = await _mediator.Send(new DeleteSubscriptionCommand(subscriptionId));
            return Ok(result);
        }

        [HttpGet("getAllSubscriptions")]
        public async Task<IActionResult> GetAllSubscriptions([FromQuery] GetAllSubscriptionsQuery query)
        {
            var sections = await _mediator.Send(query);
            //var sections = await _newsLetterSubscriptonRepository.GetAllSubscriptionEmailsAsync();
            return Ok(sections);
        }

    }
}

