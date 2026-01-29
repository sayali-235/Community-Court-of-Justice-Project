using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.AddNoticeRegistration;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.DeleteNoticeRegistration;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.UpdateNoticeRegistration;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetNoticeRegistrationById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticeOfRegistrationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly INoticeOfRegistration _noticeOfRegistration;
        public NoticeOfRegistrationController(IMediator mediator, INoticeOfRegistration noticeOfRegistration)
        {
            _mediator = mediator;
            _noticeOfRegistration = noticeOfRegistration;
        }
        [HttpPost]
        public async Task<IActionResult> AddNoticeRegistration(AddNoticeOfRegistrationDto noticeOfRegistrationDto)
        {
            var result = await _mediator.Send(new AddNoticeRegistrationCommand(noticeOfRegistrationDto));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNoticeAndRegistration([FromQuery]GetAllNoticeRegistrationQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("GetByNoticeRegistrationId")]
        public async Task<IActionResult> GetByNoticeRegistrationId(int noticeRegistrationId)
        {
            var result = await _mediator.Send(new GetNoticeRegistrationByIdQuery(noticeRegistrationId));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateNoticeRegistration(int noticeRegistrationId,UpdateNoticeOfRegistrationDto updateNoticeOfRegistrationDto)
        {
            var result = await _mediator.Send(new UpdateNoticeRegistrationCommand(noticeRegistrationId, updateNoticeOfRegistrationDto));
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteNoticeRegistration(int id)
        {
            var result = await _mediator.Send(new DeleteNoticeRegistrationCommand(id));
            return Ok(result);
        }
    }
}
