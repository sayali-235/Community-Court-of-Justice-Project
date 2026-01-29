using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Command.AddRole;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Command.DeleteRole;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Command.UpdateRole;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetRoleById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddRole")]
        public async Task<IActionResult>AddRole(AddRoleDto addRoleDto)
        {
            var content = await _mediator.Send(new AddRoleCommand(addRoleDto));
            return Ok(content);
        }
        [HttpGet("GetRoleById")]
        public async Task<IActionResult>GetRoleById(int roleId)
        {
            var content = await _mediator.Send(new GetRoleByIdQuery(roleId));
            return Ok(content);
        }
        [HttpPut("UpdateRole")]
        public async Task<IActionResult>UpdateRole( int roleId,UpdateRoleDto updateRoleDto)
        {
            var content=await _mediator.Send(new UpdateRoleCommand(roleId,updateRoleDto));
            return Ok(content);
        }
        [HttpDelete("DeleteRole")]
        public async Task<IActionResult>DeleteRole(int roleId)
        {
            var content= await _mediator.Send(new DeleteRoleCommand(roleId));
            return Ok(content);
        }
        [HttpGet("GetAllRoles")]
        public async Task<IActionResult>GetAllRole([FromQuery]GetAllRolesQuery query)
        {
            var content = await _mediator.Send(query);
            return Ok(content);
        }

    }
}
