using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly ApplicationDbContext _context;

    public AdminUserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    //public async Task<List<AdminUser>> GetAllAdminUsersAsync()
    //{
    //    return await _context.AdminUsers.ToListAsync();
    //}
    // Get all admin users (excluding soft deleted)
    public async Task<List<AdminUser>> GetAllAdminUsersAsync()
    {
        return await _context.AdminUsers
            .Where(u => !u.IsDeleted)
            .ToListAsync();
    }

    // Get specific admin user by ID (excluding soft deleted)
    public async Task<AdminUser?> GetAdminUserByIdAsync(int id)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.AdminUserId == id && !u.IsDeleted);
    }

    // Create a new admin user
    public async Task CreateAdminUserAsync(AdminUser adminUser)
    {
        adminUser.CreatedAt = DateTime.UtcNow;
        await _context.AdminUsers.AddAsync(adminUser);
        await _context.SaveChangesAsync();
    }

    // Update existing admin user
    public async Task UpdateAdminUserAsync(AdminUser adminUser)
    {
        adminUser.UpdatedAt = DateTime.UtcNow;
        _context.AdminUsers.Update(adminUser);
        await _context.SaveChangesAsync();
    }

    // Soft delete an admin user
    public async Task DeleteAdminUserAsync(int id)
    {
        var adminUser = await GetAdminUserByIdAsync(id);

        if (adminUser != null)
        {
            adminUser.IsDeleted = true;
            adminUser.UpdatedAt = DateTime.UtcNow;
            // adminUser.DeletedBy = currentUserId; // Optional tracking

            await _context.SaveChangesAsync();
        }
    }
}
