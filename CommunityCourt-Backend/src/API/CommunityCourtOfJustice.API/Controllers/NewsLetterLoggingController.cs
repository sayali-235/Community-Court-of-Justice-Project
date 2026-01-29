using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentById;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessageById;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Command;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsLetterLoggingController : ControllerBase
    {
        readonly INewsLetterLoggingRepository _newsLetterLoggingRepository;
        readonly IMediator _mediator;

        public NewsLetterLoggingController(INewsLetterLoggingRepository newsLetterLoggingRepository, IMediator mediator)
        {
            _newsLetterLoggingRepository = newsLetterLoggingRepository;
            _mediator = mediator;
        }

        [HttpGet("getAllLogs")]
        public async Task<IActionResult> GetAllLogs([FromQuery] GetAllLogsQuery query)
        {
            var logs = await _mediator.Send(query);
            return Ok(logs);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLogById(int Id)
        {
            var result = await _mediator.Send(new DeleteLogCommand(Id));
            return Ok(result);
        }

        [HttpGet("getLogById")]
        public async Task<IActionResult> GetLogById(int Id)
        {
            var result = await _newsLetterLoggingRepository.GetNewsLetterLogByIdAsync(Id);
            return Ok(result);
        }
    }
}
