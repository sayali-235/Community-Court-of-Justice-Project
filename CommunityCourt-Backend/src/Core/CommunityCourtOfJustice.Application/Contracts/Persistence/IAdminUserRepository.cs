using CommunityCourtOfJustice.Domain.Entities;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IAdminUserRepository
    {

        //Task<List<AdminUser>> GetAllAdminUsersAsync();
        Task<List<AdminUser>> GetAllAdminUsersAsync();
        Task<AdminUser?> GetAdminUserByIdAsync(int id);
        Task CreateAdminUserAsync(AdminUser adminUser);
        Task UpdateAdminUserAsync(AdminUser adminUser);
        Task DeleteAdminUserAsync(int id);
    }
}
