using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using CommunityCourtOfJustice.Application.Features.RolePermissions.Command.AddRolePermission;
using CommunityCourtOfJustice.Application.Features.RolePermissions.Command.DeleteRolePermission;
using CommunityCourtOfJustice.Application.Features.RolePermissions.Command.UpdateRolePermission;
using CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetAllRolePermissions;
using CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetRolePermissionById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RolePermissionController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddRolePermission")]
        public async Task<IActionResult> AddRolePermission(AddRolePermissionDto addRoleDto)
        {
            var content = await _mediator.Send(new AddRolePermissionCommand(addRoleDto));
            return Ok(content);
        }
        [HttpGet("GetRolePermissionById")]
        public async Task<IActionResult> GetRolePermissionById(int rolePermissionId)
        {
            var content = await _mediator.Send(new GetRolePermissionByIdQuery(rolePermissionId));
            return Ok(content);
        }
        [HttpPut("UpdateRolePermission")]
        public async Task<IActionResult> UpdateRolePermission(int rolePermissionId, UpdateRolePermissionDto updateRoleDto)
        {
            var content = await _mediator.Send(new UpdateRolePermissionCommand(rolePermissionId, updateRoleDto));
            return Ok(content);
        }
        [HttpDelete("DeleteRolePermission")]
        public async Task<IActionResult> DeleteRolePermission(int rolePermissionId)
        {
            var content = await _mediator.Send(new DeleteRolePermissionCommand(rolePermissionId));
            return Ok(content);
        }
        [HttpGet("GetAllRolesPermission")]
        public async Task<IActionResult> GetAllRolePermission()
        {
            var content = await _mediator.Send(new GetAllRolePermissionsQuery());
            return Ok(content);
        }
    }
}
