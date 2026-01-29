using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Contracts.Identity {
    public interface IPermissionService {
        Task<bool> HasPermissionAsync(int userId, string moduleName, string action);
    }
}
