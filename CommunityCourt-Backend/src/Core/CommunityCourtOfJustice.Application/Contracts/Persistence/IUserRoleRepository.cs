using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IUserRoleRepository
    {
        Task<UserRole> AddUserRoleAsync(UserRole userRole);
        Task<IEnumerable<GetAllUserRoleDto>> GetAllUserRolesAsync( );
        Task<UserRole> UpdateUserRoleAsync(UserRole userRole);
        Task<GetAllUserRoleDto> GetUserRoleByIdAsync(int userRoleId);
        Task<UserRole>GetUserRoleByUserRoleIdAsync(int userRoleId);
        Task<int>GetRoleForLoggedInUser();
        Task<bool> DeleteUserRoleAsync(UserRole userRole);
    }
}
