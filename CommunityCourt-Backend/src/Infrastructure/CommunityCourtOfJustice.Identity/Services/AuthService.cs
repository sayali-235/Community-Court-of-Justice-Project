using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Implement LoginAsync method to authenticate the user and generate JWT
        public async Task<string?> LoginAsync(string email, string password)
        {
            // Find the user by email and check if the password matches
            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == email && a.Password == password && a.IsActive == true && a.IsDeleted == false);

            // If no user found or password mismatch, return null
            if (admin == null)
                return null;

            // Generate JWT token if authentication is successful
            return GenerateJwtToken(admin);
        }

        // Method to generate JWT token
        private string GenerateJwtToken(AdminUser admin)
        {
            // Define security key and signing credentials
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Get the expiration time from appsettings
            var expirationTimeInMinutes = Convert.ToInt32(_config["JwtSettings:ExpirationTimeInMinutes"]);
            var expirationTime = DateTime.UtcNow.AddMinutes(expirationTimeInMinutes);

            // Define claims (user details to be embedded in the token)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, admin.AdminUserId.ToString()),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Name, admin.UserName),
                new Claim(ClaimTypes.Role, "Admin")
            };

            // Create the JWT token
            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: expirationTime,  // Use the expiration time from appsettings
                signingCredentials: creds
            );

            // Return the token as a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
