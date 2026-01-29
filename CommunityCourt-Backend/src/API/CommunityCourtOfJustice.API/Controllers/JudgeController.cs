using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using CommunityCourtOfJustice.Application.Features.Judges.Command.AddJudge;
using CommunityCourtOfJustice.Application.Features.Judges.Command.DeleteJudge;
using CommunityCourtOfJustice.Application.Features.Judges.Command.UpdateJudge;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetJudgeById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JudgeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public JudgeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddJudge")]
        public async Task<IActionResult>AddJudge(AddJudgeDto addJudgeDto)
        {
            var result = await _mediator.Send(new AddJudgeCommand(addJudgeDto));
            return Ok(result);
        }
        [HttpGet("GetAllJudgeByJudgeType")]
        public async Task<IActionResult>GetAllJudgeByJudgeType([FromQuery]GetAllJudgeByJudgeTypeQuery  query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetJudgeById")]
        public async Task<IActionResult>GetJudgeById(int id)
        {
            var result=await _mediator.Send(new GetJudgeByIdQuery(id));
            return Ok(result);
        }
        [HttpPut("UpdateJudge")]
        public async Task<IActionResult>UpdateJudge(int id,UpdateJudgeDto updateJudgeDto)
        {
            var result=await _mediator.Send(new UpdateJudgeCommand(id, updateJudgeDto));
            return Ok(result);
        }
        [HttpDelete("DeleteJudge")]
        public async Task<IActionResult>DeleteJudge(int id)
        {
            var result=await _mediator.Send(new DeleteJudgeCommand(id));
            return Ok(result);
        }
    }
}
