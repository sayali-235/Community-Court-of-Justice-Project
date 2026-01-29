using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using CommunityCourtOfJustice.Application.Features.Permissions.Command.AddPermission;
using CommunityCourtOfJustice.Application.Features.Permissions.Command.DeletePermission;
using CommunityCourtOfJustice.Application.Features.Permissions.Command.UpdatePermission;
using CommunityCourtOfJustice.Application.Features.Permissions.Query.GetAllPermissions;
using CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionById;
using CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionByRoleIdAndModuleName;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PermissionController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddPermission")]
        public async Task<IActionResult> AddPermission([FromBody] List<AddPermissionDto> addPermissionDto)
        {
            var content = await _mediator.Send(new AddPermissionCommand(addPermissionDto));
            return Ok(content);
        }
        [HttpGet("GetPermissionById")]
        public async Task<IActionResult> GetPermissionById(int permissionId)
        {
            var content = await _mediator.Send(new GetPermissionByIdQuery(permissionId));
            return Ok(content);
        }
        [HttpPut("UpdatePermission")]
        public async Task<IActionResult> UpdatePermission(List<UpdatePermissionDto> updatePermissionDto)
        {
            var content = await _mediator.Send(new UpdatePermissionCommand(updatePermissionDto));
            return Ok(content);
        }
        [HttpDelete("DeletePermission")]
        public async Task<IActionResult> DeletePermission(int permissionId)
        {
            var content = await _mediator.Send(new DeletePermissionCommand(permissionId));
            return Ok(content);
        }
        [HttpGet("GetAllPermissions")]
        public async Task<IActionResult> GetAllPermission([FromQuery] GetAllPermissionsQuery query)
        {
            var content = await _mediator.Send(query);
            return Ok(content);
        }
        [HttpGet("GetPermissionByRoleIdAndModuleName")]
        public async Task<IActionResult> GetPermissionByRoleIdAndModuleName(string moduleName)
        {
            var content=await _mediator.Send(new GetPermissionByRoleIdAndModuleNameQuery(moduleName));  
            return Ok(content);
        }
    }
}
