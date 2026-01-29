using CommunityCourtOfJustice.Application.Models.Authentication;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CommunityCourtOfJustice.Application.Contracts.Infrastructure;

namespace CommunityCourtOfJustice.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public PasswordController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var user = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive == true && u.IsDeleted == false);
            if (user == null) return NotFound("Email not found.");

            var otp = new Random().Next(100000, 999999).ToString();
            user.OTP = otp;
            user.OTPGeneratedAt = DateTime.UtcNow;
            user.IsOTPVerified = false;
            await _context.SaveChangesAsync();

            var placeholders = new Dictionary<string, string>
            {
                { "OTP", otp }
            };

            await _emailService.SendTemplatedEmailAsync(
                user.Email,
                "OTP Verification", // Make sure the file is named OtpTemplate.html
                placeholders
            );


            //return Ok("OTP has been sent to your email.");
            return Ok(new { message = "OTP has been sent to your email." });

        }   

        [HttpPost("confirm-otp")]
        public async Task<IActionResult> ConfirmOtp([FromBody] ConfirmOtpRequest request)
        {
            var user = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Email == request.Email && u.OTP == request.Otp);

            if (user == null || user.OTPGeneratedAt == null || (DateTime.UtcNow - user.OTPGeneratedAt.Value).TotalMinutes > 10)
                return BadRequest("Invalid or expired OTP.");

            user.IsOTPVerified = true;
            await _context.SaveChangesAsync();

            return Ok("OTP verified successfully.");
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u =>
                    u.Email == request.Email &&
                    u.IsActive == true &&
                    u.IsDeleted == false);

            if (user == null ||
                user.OTPGeneratedAt == null ||
                user.OTP != request.Otp ||
                (DateTime.UtcNow - user.OTPGeneratedAt.Value).TotalMinutes > 10)
            {
                return BadRequest("Invalid or expired OTP.");
            }

            if (user.Password == request.NewPassword)
            {
                return BadRequest("New password cannot be the same as the old password.");
            }

            user.Password = request.NewPassword;
            user.OTP = null;
            user.OTPGeneratedAt = null;
            user.IsOTPVerified = false;
            user.UpdatedAt = DateTime.UtcNow;

            var placeholders = new Dictionary<string, string>
            {
                { "EMAIL", user.Email }
            };

            await _emailService.SendTemplatedEmailAsync(
                user.Email,
                "Reset Password Confirmation", // Make sure this template exists
                placeholders
            );

            await _context.SaveChangesAsync();

            return Ok(new { message = "Password has been reset successfully." });
        }



    }
}
