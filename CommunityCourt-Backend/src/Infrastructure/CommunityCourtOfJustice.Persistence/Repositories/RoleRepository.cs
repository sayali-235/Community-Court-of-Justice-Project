using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public RoleRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<Role> AddRoleAsync(Role role)
        {      
            role.CreatedAt = DateTime.Now;
            role.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Roles.AddAsync(role);
            await _applicationDbContext.SaveChangesAsync();
            return role;
        }

        public async Task<bool> DeleteRoleAsync(Role role)
        { 
            role.DeletedAt = DateTime.Now;
            role.DeletedBy=int.Parse(_loggedInUserService.UserId);
            role.IsDeleted = true;
            _applicationDbContext.Roles.Update(role);
            await _applicationDbContext.SaveChangesAsync();  
            return true;
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync(GetAllRolesQuery request)
        { 
            var baseQuery=_applicationDbContext.Roles.Where(x=>x.IsDeleted ==false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<Role,GetAllRolesQuery>(baseQuery, request);
            return await query.ToListAsync();
        }

        public async Task<Role> GetRoleByIdAsync(int roleId)
        { 
            var content=await _applicationDbContext.Roles.FindAsync(roleId);
            return content;
        }

        public async Task<Role> UpdateRoleAsync(Role role)
        { 
            role.UpdatedAt = DateTime.Now;
            role.UpdatedBy=int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Roles.Update(role);
            await _applicationDbContext.SaveChangesAsync();
            return role;
        }
    }
}
