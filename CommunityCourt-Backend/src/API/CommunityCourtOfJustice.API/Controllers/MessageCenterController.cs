using Azure.Messaging;
using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentById;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuByMenuId;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddMessage;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddReply;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Command.DeleteMessage;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessageById;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessages;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Repositories;
using MediatR;  
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageCenterController : ControllerBase
    {
        readonly IEmailTemplateRepository _emailTemplateRepository;
        readonly IMediator _mediator;
        readonly IEmailService _emailService;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IMessageCenterRepository _messageCenterRepository;


        public MessageCenterController(IMessageCenterRepository messageCenterRepository,IServiceScopeFactory serviceScopeFactory,IEmailTemplateRepository emailTemplateRepository, IMediator mediator, IEmailService emailService)
        {
            _emailTemplateRepository = emailTemplateRepository;
            _mediator = mediator;
            _emailService = emailService;
            _serviceScopeFactory = serviceScopeFactory;
            _messageCenterRepository = messageCenterRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessagesandQuestions([FromQuery] GetMessagesQuery query)
        {
            //var allmessages = await _mediator.Send(new GetMessagesQuery());
            var sections = await _mediator.Send(query);
            return Ok(sections);
        }

        [HttpGet("getAllMessages")]
        public async Task<IActionResult> GetAllMessages()
        {
            var allmessages = await _messageCenterRepository.GetAllMessages();
            return Ok(allmessages);
        }
        [HttpGet("getReplies")]
        public async Task<IActionResult> GetReplies([FromQuery] GetMessagesQuery query)
        {
            var allmessages = await _messageCenterRepository.GetMessagesReplies(query);
            return Ok(allmessages);
        }


        [HttpPost]
        public async Task<IActionResult> AddMessageAsync(MessageCenterDto messageCenterDto)
        {
            var result = await _mediator.Send(new AddMessageCommand(messageCenterDto));
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMessageById(int messageId)
        {
            var result = await _mediator.Send(new DeleteMessageCommand(messageId));
            return Ok(result);
        }

        [HttpPost("adminreply")]
        public async Task<IActionResult> AddReplyAsync([FromQuery] int messageId,AddReplyDto messageCenter)
        {
            messageCenter.Name = "System";
            messageCenter.Email = "ccjneosoft@gmail.com";
            var pmessage = await _messageCenterRepository.GetMessageByIdAsync(messageId);
            var result = await _mediator.Send(new AddReplyCommand(messageId,messageCenter));
            var placeholders = new Dictionary<string, string> {
                { "EMAIL", messageCenter.Email },
                { "NAME", messageCenter.Name },
                { "MESSAGE", messageCenter.MessageContent },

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
                            pmessage.Email,
                            "messagecenter",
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
            return Ok(result);
        }

        [HttpGet("getById")]
        public async Task<IActionResult> GetMessageById(int messageId)
        {
            var result = await _mediator.Send(new GetMessageByIdQuery(messageId));
            return Ok(result);
        }

        //[HttpPost("sendCustomEmail")]
        //public async Task<IActionResult> SendCustomEmail([FromBody] request)
        //{
        //    try
        //    {
        //        await _emailService.SendCustomAsync(
        //            request.From,
        //            request.To,
        //            request.Subject,
        //            request.Body,
        //            request.SmtpHost,
        //            request.SmtpPort,
        //            request.SmtpUser,
        //            request.SmtpPass
        //        );

        //        return Ok(new { message = "Email sent successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Failed to send email.", error = ex.Message });
        //    }
        //}

    }
}
