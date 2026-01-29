using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string email, string password);
    }
}
