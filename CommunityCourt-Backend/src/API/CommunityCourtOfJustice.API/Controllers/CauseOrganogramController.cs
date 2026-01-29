using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.AddCauseOrganogram;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.DeleteCauseOrganogram;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.UpdateCauseOrganogram;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetCauseOrganogramById;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CauseOrganogramController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CauseOrganogramController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddCauseOrganogram")]
        public async Task<IActionResult>AddCauseOrganogram(AddCauseOrganogramDto addCauseOrganogramDto, string typeofPage)
        {
            var result=await _mediator.Send(new AddCauseOrganogramCommand(addCauseOrganogramDto, typeofPage));
            return Ok(result);
        }
        [HttpGet("GetContentByTypeofPage")]
        public async Task<IActionResult>GetContentByTypeofPage([FromQuery] GetContentByTypeofPageQuery query)
        {
            var result=await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetCauseOrganogramById")]
        public async Task<IActionResult>GetCauseOrganogramById(int id)
        {
            var result = await _mediator.Send(new GetCauseOrganogramByIdQuery(id));
            return Ok(result);
        }
        [HttpDelete("DeleteCauseOrganogram")]
        public async Task<IActionResult>DeleteCauseOrganogram(int id)
        {
            var result = await _mediator.Send(new DeleteCauseOrganogramCommand(id));
            return Ok(result);
        }
        [HttpPut("UpdateCauseOrganogram")]
        public async Task<IActionResult>UpdateCauseOrganogram(int id,UpdateCauseOrganogramDto updateCauseOrganogramDto)
        {
            var result = await _mediator.Send(new UpdateCauseOrganogramCommand(id, updateCauseOrganogramDto));
            return Ok(result);
        }
    }
}
