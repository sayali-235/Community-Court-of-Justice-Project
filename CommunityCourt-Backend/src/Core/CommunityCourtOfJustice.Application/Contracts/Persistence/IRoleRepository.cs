using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IRoleRepository
    {
        Task<Role>AddRoleAsync(Role role);
        Task<IEnumerable<Role>> GetAllRolesAsync(GetAllRolesQuery request);
        Task<Role>UpdateRoleAsync(Role role);
        Task<Role>GetRoleByIdAsync(int roleId);
        Task<bool>DeleteRoleAsync(Role role); 
    }
}
