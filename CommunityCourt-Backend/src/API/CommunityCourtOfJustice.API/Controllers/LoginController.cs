using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Models.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILoggedInUserService _loggedInUserService;

        public LoginController(IAuthService authService, ILoggedInUserService loggedInUserService)
        {
            _authService = authService;
            _loggedInUserService = loggedInUserService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminLoginRequest request)
        {
            var useridtesting = _loggedInUserService.UserId;

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Email and password are required.");

            // Call the LoginAsync method from the AuthService
            var token = await _authService.LoginAsync(request.Email, request.Password);

            if (token == null)
                return Unauthorized("Invalid credentials");

            // Return the token and user info in the response
            return Ok(new
            {
                message = "Login successful",
                token,
                user = new
                {
                    request.Email,
                    // Add other user details as needed (e.g., Id, Role)
                }
            });
        }
    }
}
