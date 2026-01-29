using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IDownloadMediaLogRepository
    {
        Task<DownloadMediaLog> AddDownloadMediaLogAsync(DownloadMediaLog downloadMediaLog);
    }
}
