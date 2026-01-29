using System;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.API.Service {
    public class PermissionService : IPermissionService {
        private readonly ApplicationDbContext _context;

        public PermissionService(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<bool> HasPermissionAsync(int userId, string moduleName, string action) {
            return await _context.UserRoles
                .Where(ur => ur.AdminUserId == userId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .AnyAsync(rp => rp.Permission.ModuleName == moduleName );
        }
    }
}
