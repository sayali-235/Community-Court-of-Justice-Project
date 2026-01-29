
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public UserRoleRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<UserRole> AddUserRoleAsync(UserRole userRole)
        { 
            userRole.CreatedAt = DateTime.Now;
            userRole.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.AddAsync(userRole);
            await _applicationDbContext.SaveChangesAsync();
            return userRole;
        }

        public async Task<bool> DeleteUserRoleAsync(UserRole userRole)
        { 
            userRole.DeletedAt = DateTime.Now;
            userRole.DeletedBy=int.Parse(_loggedInUserService.UserId);
            userRole.IsDeleted = true;
            _applicationDbContext.UserRoles.Update(userRole);
            await _applicationDbContext.SaveChangesAsync();
            return true; 
        }

        public async Task<IEnumerable<GetAllUserRoleDto>> GetAllUserRolesAsync()
        {
            return await _applicationDbContext.UserRoles
                .Where(ur => !ur.IsDeleted)
                .Select(ur => new GetAllUserRoleDto
                {
                    UserRoleId = ur.UserRoleId,
                    RoleId = ur.RoleId,
                    AdminUserId = ur.AdminUserId,
                    UserName = ur.User.UserName,
                    RoleName = ur.Role.RoleName
                })
                .ToListAsync();
        }


        public async Task<GetAllUserRoleDto?> GetUserRoleByIdAsync(int userRoleId)
        {
            var dto = await _applicationDbContext.UserRoles
                .Where(ur => ur.UserRoleId == userRoleId && !ur.IsDeleted)
                .Select(ur => new GetAllUserRoleDto
                {
                    UserRoleId = ur.UserRoleId,
                    RoleId = ur.RoleId,
                    AdminUserId = ur.AdminUserId,
                    UserName = ur.User.UserName,
                    RoleName = ur.Role.RoleName
                })
                .FirstOrDefaultAsync();

            return dto;
        }

        public async Task<UserRole> GetUserRoleByUserRoleIdAsync(int userRoleId)
        { 
            var userRole = await _applicationDbContext.UserRoles.FindAsync(userRoleId);
            return userRole;
        }

        public async Task<UserRole> UpdateUserRoleAsync(UserRole userRole)
        { 
            userRole.UpdatedAt=DateTime.Now;
            userRole.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.UserRoles.Update(userRole);
            await _applicationDbContext.SaveChangesAsync();         
            return userRole;
        }
        public async Task<int> GetRoleForLoggedInUser()
        {
            var id = int.Parse(_loggedInUserService.UserId);

            var roleId = await _applicationDbContext.UserRoles
                .Where(x => x.AdminUserId == id && !x.IsDeleted)
                .Select(x => x.RoleId)   
                .FirstOrDefaultAsync();

            return roleId;
        }


    }
}
