using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.EmailTemp.Command;
using CommunityCourtOfJustice.Application.Features.EmailTemp.Query;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.UpdateNewsLetterSubscription;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailTemplateController : ControllerBase
    {
        readonly IEmailTemplateRepository _emailTemplateRepository;
        readonly IMediator _mediator;
        readonly IEmailService _emailService;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public EmailTemplateController(IEmailTemplateRepository emailTemplateRepository, IMediator mediator, IEmailService emailService, IServiceScopeFactory serviceScopeFactory)
        {
            _emailTemplateRepository = emailTemplateRepository;
            _mediator = mediator;
            _emailService = emailService;
            _serviceScopeFactory = serviceScopeFactory;
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmailTemplate(int Id, EmailTemplate emailTemplate)
        {
            var result = await _mediator.Send(new UpdateEmailTemplateCommand(Id, emailTemplate));
            return Ok(result);
        }

        [HttpGet("getAllTemplates")]
        public async Task<IActionResult> GetAllTemplates([FromQuery] GetAllEmailTemplatesQuery query)
        {
            var emails = await _mediator.Send(query);
            return Ok(emails);
        }

        [HttpGet("GetTemplateById")]
        public async Task<IActionResult> GetTemplateByMenuId(int id)
        {
            var result = await _emailTemplateRepository.GetEmailTemplateByIdAsync(id);
            return Ok(result);
        }
    }
}
