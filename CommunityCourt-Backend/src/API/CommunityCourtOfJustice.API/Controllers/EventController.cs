using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using CommunityCourtOfJustice.Application.Features.EventMenu.Command.AddEvent;
using CommunityCourtOfJustice.Application.Features.EventMenu.Command.DeleteEvent;
using CommunityCourtOfJustice.Application.Features.EventMenu.Command.UpdateEvent;
using CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllArchievedProceedings;
using CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllEventByEventType;
using CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetEventById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EventController(IMediator mediator)
        {
            _mediator = mediator;   
        }
        [HttpGet("GetAllEventByEventType")]
        public async Task<IActionResult>GetAllEventByEventType([FromQuery]GetAllEventByEventTypeQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetEventByEventId")]
        public async Task<IActionResult>GetEventByEventId(int eventId)
        {
            var result=await _mediator.Send(new GetEventByIdQuery(eventId));
            return Ok(result);
        }
        //[HttpPost("AddEvent")]
        //public async Task<IActionResult>AddEvent(AddEventDto addEventDto)
        //{
        //    var result=await _mediator.Send(new AddEventCommand(addEventDto));
        //    return Ok(result);
        //}
        [HttpPost("AddEvent")]
        public async Task<IActionResult> AddEvent([FromForm] AddEventDto addEventDto)
        {
            var result = await _mediator.Send(new AddEventCommand(addEventDto));
            return Ok(result);
        }

        //[HttpPut("UpdateEVent")]
        //public async Task<IActionResult> UpdateEvent(int eventId, UpdateEventDto updateEventDto)
        //{
        //    var result = await _mediator.Send(new UpdateEventCommand(eventId, updateEventDto));
        //    return Ok(result);
        //}

            [HttpPut("UpdateEvent")]
            public async Task<IActionResult> UpdateEvent(int eventId, [FromForm] UpdateEventDto updateEventDto)
            {
                var result = await _mediator.Send(new UpdateEventCommand(eventId, updateEventDto));
                return Ok(result);
            }

        //[HttpDelete("DeleteEvent")]
        //public async Task<IActionResult>DeleteEvent(int eventId)
        //{
        //    var result=await _mediator.Send(new DeleteEventCommand(eventId));
        //    return Ok(result);
        //}
        [HttpDelete("DeleteEvent")]  
        public async Task<IActionResult> DeleteEvent([FromQuery(Name = "id")] int eventId)
        {
            var result = await _mediator.Send(new DeleteEventCommand(eventId));
            return Ok(result);
        }

        [HttpGet("GetAllArchievedProceedings")]
        public async Task<IActionResult> GetAllArchievedProceedings()
        {
            var sections = await _mediator.Send(new GetAllArchievedProceedingsQuery());
            return Ok(sections);
        }
    }
}
