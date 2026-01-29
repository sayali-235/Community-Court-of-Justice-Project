using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.AddLegalResources;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.DeleteLegalResource;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.UpdateLegalResources;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetAllLegalResources;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByPageType;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetLegalResourceById;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LegalResourceController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LegalResourceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddLegalResource")]
        public async Task<IActionResult>AddLegalResource(AddLegalResourceDto addLegalResourceDto)
        {
            var content=await _mediator.Send(new AddLegalResourceCommand(addLegalResourceDto));
            return Ok(content);

        }
        [HttpGet("GetAllLegalResource")]
        public async Task<IActionResult> GetAllLegalResource([FromQuery] GetAllLegalResourceQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetLegalResourceById")]
        public async Task<IActionResult>GetLegalResourceById(int legalResourceId)
        {
            var result = await _mediator.Send(new GetLegalResourceByIdQuery(legalResourceId));
            return Ok(result);
        }
        [HttpPut("UpdateLegalResource")]
        public async Task<IActionResult>UpdateLegalResource([FromQuery]int legalResourceId,[FromBody]UpdateLegalResourceDto updateLegalResourceDto)
        {
            var result = await _mediator.Send(new UpdateLegalResourceCommand(legalResourceId,updateLegalResourceDto));
            return Ok(result);
        }
        [HttpDelete("DeleteLegalResource")]
        public async Task<IActionResult>DeleteLegalResource(int legalResourceId )
        {
            var result = await _mediator.Send(new DeleteLegalResourceCommand(legalResourceId));
            return Ok(result);
        }
        [HttpGet("GetContentByMenuId")]
        public async Task<IActionResult>GetLegalResourceContentByMenuId([FromQuery]GetContentByMenuIdQuery query)
        {
            var result=await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetContentByPageType")]
        public async Task<IActionResult>GetContentByPageType([FromQuery]GetContentByPageTypeQuery query)
        {
            var result=await _mediator.Send (query);   
            return Ok(result);
        }
    }
}
