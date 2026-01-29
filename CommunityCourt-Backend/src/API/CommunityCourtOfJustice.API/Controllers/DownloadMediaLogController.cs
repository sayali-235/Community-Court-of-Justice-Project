using CommunityCourtOfJustice.Application.Features.UserDownloadMediaLog.Command.AddDownloadMediaLog;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadMediaLogController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DownloadMediaLogController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> AddDownloadMedialog(DownloadMediaLog downloadMediaLog)
        {
            var result = await _mediator.Send(new AddDownloadMediaLogCommand(downloadMediaLog));
            return Ok(result);
        }
    }
}
