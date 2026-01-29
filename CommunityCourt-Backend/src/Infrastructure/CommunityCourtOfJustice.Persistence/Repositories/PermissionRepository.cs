using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Permissions.Query.GetAllPermissions;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        private readonly IUserRoleRepository _roleRepository;
        public PermissionRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService, IUserRoleRepository roleRepository)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
            _roleRepository = roleRepository;
        }
        public async Task<List<Permission>> AddPermissionsAsync(List<Permission> permissions)
        {
            var createdBy = 1;
            var currentTime = DateTime.Now;

            foreach (var permission in permissions)
            {
                permission.CreatedAt = currentTime;
                permission.CreatedBy = createdBy;
            }

            await _applicationDbContext.Permissions.AddRangeAsync(permissions);
            await _applicationDbContext.SaveChangesAsync();

            return permissions;
        }


        public async Task<bool> DeletePermissionAsync(Permission permission)
        {
            permission.DeletedAt = DateTime.Now;
            permission.DeletedBy = int.Parse(_loggedInUserService.UserId);
            //permission.DeletedBy = 6;
            permission.IsDeleted = true;
            _applicationDbContext.Permissions.Update(permission);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Permission>> GetAllPermissionAsync(GetAllPermissionsQuery request)
        {
            var baseQuery = _applicationDbContext.Permissions.Where(x => x.IsDeleted == false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<Permission, GetAllPermissionsQuery>(baseQuery, request);
            return await query.ToListAsync();
        }

        public async Task<Permission> GetPermissionByIdAsync(int permissionId)
        {
            var content = await _applicationDbContext.Permissions.FindAsync(permissionId);
            return content;
        }


        public async Task<List<Permission>> UpdatePermissionAsync(List<Permission> permissions)
        {
            var updatedBy = 1;
            var updatedAt = DateTime.Now;

            foreach (var permission in permissions)
            {
                permission.UpdatedBy = updatedBy;
                permission.UpdatedAt = updatedAt;
                _applicationDbContext.Permissions.Update(permission);
            }

            await _applicationDbContext.SaveChangesAsync();
            return permissions;
        }

        public async Task<Permission> GetPermissionByRoleIdAndModuleName(string moduleName)
        {
            int roleId = await _roleRepository.GetRoleForLoggedInUser();
            //int roleId = 1;

            var permission = await _applicationDbContext.Permissions
                                   .FirstOrDefaultAsync(x => x.RoleId == roleId && x.ModuleName == moduleName);

            return permission;
        }

    }
}
