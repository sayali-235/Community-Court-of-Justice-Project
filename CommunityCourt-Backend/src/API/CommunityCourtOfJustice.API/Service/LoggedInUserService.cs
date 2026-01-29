using System.Security.Claims;
using CommunityCourtOfJustice.Application.Contracts.Identity;

namespace CommunityCourtOfJustice.API.Service
{
    public class LoggedInUserService : ILoggedInUserService
    {
        public string? UserId { get; }=null;

        //public LoggedInUserService(IHttpContextAccessor contextAccessor)
        //{
        //    UserId = contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        //}

        public LoggedInUserService(IHttpContextAccessor contextAccessor)
        {
            var httpContext = contextAccessor.HttpContext;
            var user = httpContext?.User;

            if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
            {
                UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            }
            else
            {
                UserId = string.Empty;
            }
        }
    }
}
