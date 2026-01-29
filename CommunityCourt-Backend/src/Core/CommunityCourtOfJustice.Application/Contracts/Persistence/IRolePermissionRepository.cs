using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IRolePermissionRepository
    {
        Task<RolePermission> AddRolePermissionAsync(RolePermission rolePermission);
        Task<IEnumerable<RolePermission>> GetAllRolePermissionAsync();
        Task<RolePermission> UpdateRolePermissionAsync(RolePermission rolePermission);
        Task<RolePermission> GetRolePermissionByIdAsync(int rolePermissionId);
        Task<bool> DeleteRolePermissionAsync(RolePermission rolePermission);
    }
}
