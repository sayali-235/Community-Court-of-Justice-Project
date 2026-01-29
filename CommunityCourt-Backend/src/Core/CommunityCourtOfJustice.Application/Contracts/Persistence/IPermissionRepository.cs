using CommunityCourtOfJustice.Application.Features.Permissions.Query.GetAllPermissions;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IPermissionRepository
    {
        Task<IEnumerable<Permission>> GetAllPermissionAsync(GetAllPermissionsQuery request);
        Task<List<Permission>> AddPermissionsAsync(List<Permission> permissions);
        Task<bool> DeletePermissionAsync(Permission permission);
        Task<Permission> GetPermissionByIdAsync(int permissionId);
        Task<List<Permission>> UpdatePermissionAsync(List<Permission> permissions);
        Task<Permission>GetPermissionByRoleIdAndModuleName(  string moduleName);

    }
}
