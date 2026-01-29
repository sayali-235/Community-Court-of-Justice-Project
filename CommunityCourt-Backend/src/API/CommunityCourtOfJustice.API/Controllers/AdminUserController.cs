using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using CommunityCourtOfJustice.Application.Features.AdminUser.Command.CreateAdminUser;
using CommunityCourtOfJustice.Application.Features.AdminUser.Command.DeleteAdminUser;
using CommunityCourtOfJustice.Application.Features.AdminUser.Command.UpdateAdminUser;
using CommunityCourtOfJustice.Application.Features.AdminUser.Query.GetAdminUserById;
using CommunityCourtOfJustice.Application.Features.AdminUser.Query.GetAllAdminusers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/AdminUser
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllAdminusersQuery());
            return Ok(result);
        }

        // GET: api/AdminUser/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetAdminUserByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/AdminUser
        [HttpPost]
        public async Task<IActionResult> Create(CreateAdminUserDto command)
        {
            var result = await _mediator.Send(new CreateAdminUserCommand(command)); 
            return CreatedAtAction(nameof(GetById), new { id = result }, null);
        }

        // PUT: api/AdminUser/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAdminUserCommand command)
        {
            if (id != command.AdminUserDto.AdminUserId)
                return BadRequest("Mismatched ID");

            var result = await _mediator.Send(command);
            return result ? NoContent() : NotFound();
        }

        // DELETE: api/AdminUser/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteAdminUserCommand(id));
            return result ? NoContent() : NotFound();
        }
    }
}
