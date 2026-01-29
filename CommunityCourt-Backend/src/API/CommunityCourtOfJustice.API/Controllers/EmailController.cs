using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Models.Mail;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("SendEmail")]
        public async Task<IActionResult> SendEmail([FromBody] Email email)
        {
            if (string.IsNullOrEmpty(email.To) || string.IsNullOrEmpty(email.Subject) || string.IsNullOrEmpty(email.Body))
            {
                return BadRequest("Email, subject, and body are required.");
            }

            try
            {
                await _emailService.SendAsync(email.To, email.Subject, email.Body);
                return Ok(new { message = "Email sent successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to send email", error = ex.Message });
            }
        }
        [HttpPost("SendTemplatedEmail")]
        public async Task<IActionResult> SendTemplatedEmail([FromBody] TemplatedEmailRequest request)
        {
            if (string.IsNullOrEmpty(request.To) || string.IsNullOrEmpty(request.TemplateName))
            {
                return BadRequest("To address and template name are required.");
            }

            try
            {
                await _emailService.SendTemplatedEmailAsync(request.To, request.TemplateName, request.Placeholders);

                return Ok(new { message = "Templated email sent successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to send templated email", error = ex.Message });
            }
        }
    }
}
