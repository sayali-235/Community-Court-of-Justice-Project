using System.Data;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public RolePermissionRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<RolePermission> AddRolePermissionAsync(RolePermission rolePermission)
        {
            rolePermission.CreatedAt = DateTime.Now;
            //rolePermission.CreatedBy = int.Parse(_loggedInUserService.UserId);
            rolePermission.CreatedBy = 6;
            await _applicationDbContext.RolePermissions.AddAsync(rolePermission);
            await _applicationDbContext.SaveChangesAsync();
            return rolePermission;
        }

        public async Task<bool> DeleteRolePermissionAsync(RolePermission rolePermission)
        {
            rolePermission.DeletedAt = DateTime.Now;
            //rolePermission.DeletedBy = int.Parse(_loggedInUserService.UserId);
            rolePermission.DeletedBy = 6;
            rolePermission.IsDeleted = true;
            _applicationDbContext.RolePermissions.Update(rolePermission);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RolePermission>> GetAllRolePermissionAsync()
        {
            return await _applicationDbContext.RolePermissions
                        .Include(rp => rp.Role)
                            .ThenInclude(r => r.UserRoles)
                                .ThenInclude(ur => ur.User)
                        .Include(rp => rp.Permission)
                        .Where(rp => !rp.IsDeleted)
                        .ToListAsync();
        }

        public async Task<RolePermission> GetRolePermissionByIdAsync(int rolePermissionId)
        {
            return await _applicationDbContext.RolePermissions
                        .Include(rp => rp.Role)
                            .ThenInclude(r => r.UserRoles)
                                .ThenInclude(ur => ur.User)
                        .Include(rp => rp.Permission)
                        .FirstOrDefaultAsync(rp => !rp.IsDeleted && rp.RolePermissionId == rolePermissionId);
                        
        }

        public async Task<RolePermission> UpdateRolePermissionAsync(RolePermission rolePermission)
        {
            rolePermission.UpdatedAt = DateTime.Now;
            //rolePermission.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            rolePermission.UpdatedBy = 6;
            _applicationDbContext.RolePermissions.Update(rolePermission);
            await _applicationDbContext.SaveChangesAsync();
            return rolePermission;
        }
        //public async Task<Role> AddRoleAsync(Role role)
        //{
        //    role.CreatedAt = DateTime.Now;
        //    role.CreatedBy = int.Parse(_loggedInUserService.UserId);
        //    await _applicationDbContext.Roles.AddAsync(role);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return role;
        //}

        //public async Task<bool> DeleteRoleAsync(Role role)
        //{
        //    role.DeletedAt = DateTime.Now;
        //    role.DeletedBy = int.Parse(_loggedInUserService.UserId);
        //    role.IsDeleted = true;
        //    _applicationDbContext.Roles.Update(role);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return true;
        //}

        //public async Task<IEnumerable<Role>> GetAllRolesAsync(GetAllRolesQuery request)
        //{
        //    var baseQuery = _applicationDbContext.Roles.Where(x => x.IsDeleted == false).AsQueryable();
        //    var query = DynamicSearchHelper.ApplyDynamicFilters<Role, GetAllRolesQuery>(baseQuery, request);
        //    return await query.ToListAsync();
        //}

        //public async Task<Role> GetRoleByIdAsync(int roleId)
        //{
        //    var content = await _applicationDbContext.Roles.FindAsync(roleId);
        //    return content;
        //}

        //public async Task<Role> UpdateRoleAsync(Role role)
        //{
        //    role.UpdatedAt = DateTime.Now;
        //    role.UpdatedBy = int.Parse(_loggedInUserService.UserId);
        //    _applicationDbContext.Roles.Update(role);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return role;
        //}
    }
}
