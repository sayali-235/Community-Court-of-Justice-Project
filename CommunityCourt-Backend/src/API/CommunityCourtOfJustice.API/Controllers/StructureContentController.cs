using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Features.Home.Command.AddBanner;
using CommunityCourtOfJustice.Application.Features.StructureContents.Command;
using CommunityCourtOfJustice.Application.Features.StructureContents.Command.DeleteStructureContent;
using CommunityCourtOfJustice.Application.Features.StructureContents.Command.UpdateStructureContent;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetAllStructureContent;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetContentByStructureContentParentId;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetStructureContentById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StructureContentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StructureContentController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddStructureContent")]
        public async Task<IActionResult>AddStructureContent(AddStructureContentDto addStructureContentDto)
        {
            var result = await _mediator.Send(new AddStructureContentCommand(addStructureContentDto));
            return Ok(result); 
        }
        [HttpGet("GetAllStructureContent")]
        public async Task<IActionResult>GetAllStructureContent([FromQuery]GetAllStructureContentQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok (result);
        }
        [HttpGet("GetStructureContentById")]
        public async Task<IActionResult>GetStructureContentById(int id)
        {
            var result=await _mediator.Send(new GetStructureContentByIdQuery(id));
            return Ok(result);
        }
        [HttpPut("UpdateStructureContent")]
        public async Task<IActionResult>UpdateStructureContent(int id, UpdateStructureContentDto  updateStructureContentDto)
        {
            var result = await _mediator.Send(new UpdateStructureContentCommand(id, updateStructureContentDto));
            return Ok(result);
        }
        [HttpDelete("DeleteStructureContent")]
        public async Task<IActionResult>DeleteStructureContent(int id)
        {
            var result = await _mediator.Send(new DeleteStructureContentCommand(id));
            return Ok(result);
        }
        [HttpGet("GetContentByStructureContentParentId")]
        public async Task<IActionResult>GetContentByStructureContentParentId(int structureContentParentId)
        {
            var result =await _mediator.Send(new GetContentByStructureContentParentIdQuery(structureContentParentId));
            return Ok(result);
        }
    }
}
