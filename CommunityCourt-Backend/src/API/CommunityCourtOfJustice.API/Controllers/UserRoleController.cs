using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.AddUserRole;
using CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.DeleteUserRole;
using CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.UpdateUserRole;
using CommunityCourtOfJustice.Application.Features.UserRoleMenu.Query.GetAllUserRoles;
using CommunityCourtOfJustice.Application.Features.UserRoleMenu.Query.GetUserRoleById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserRoleController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("GetAllUserRoles")]
        public async Task<IActionResult>GetAllUserRoles()
        {
            var result = await _mediator.Send(new GetAllUserRoleQuery());
            return Ok(result);
        }
        [HttpGet("GetByUserRoleId")]
        public async Task<IActionResult>GetUserRoleById(int userRoleId)
        {
            var result = await _mediator.Send(new GetUserRoleByIdQuery(userRoleId));
            return Ok(result);
        }
        [HttpPost("AddUserRole")]
        public async Task<IActionResult>AddUserRoleAsync(AddUserRoleDto addUserRoleDto)
        {
            var result = await _mediator.Send(new AddUserRoleCommand(addUserRoleDto));
            return Ok(result);
        }
        [HttpPut("UpdateUserRole")]
        public async Task<IActionResult>UpdateUserRole(int userRoleId,UpdateUserRoleDto updateUserRoleDto)
        {
            var result= await _mediator.Send(new UpdateUserRoleCommand(userRoleId,updateUserRoleDto));  
            return Ok(result);
        }
        [HttpDelete("DeleteUserRole")]
        public async Task<IActionResult>DeleteUserRole(int userRoleId)
        {
            var result =await _mediator.Send(new DeleteUserRoleCommand(userRoleId));
            return Ok(result);
        }

    }
}
