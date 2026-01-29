using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class DownloadMediaLogRepository : IDownloadMediaLogRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public DownloadMediaLogRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
        }
        public async Task<DownloadMediaLog> AddDownloadMediaLogAsync(DownloadMediaLog downloadMediaLog)
        {
            await _applicationDbContext.DownloadMediaLogs.AddAsync(downloadMediaLog);
            await _applicationDbContext.SaveChangesAsync();
            return downloadMediaLog;    
        }
    }
}
