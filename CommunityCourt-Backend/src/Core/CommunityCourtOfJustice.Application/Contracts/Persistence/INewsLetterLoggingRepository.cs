using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface INewsLetterLoggingRepository
    {
        Task<IEnumerable<NewsletterSubscriptionLog>> GetAllLoggsAsync(GetAllLogsQuery request);
        Task<NewsletterSubscriptionLog> GetNewsLetterLogByIdAsync(int newsLetterLogId);
        Task<bool> DeleteNewsLetterLogAsync(NewsletterSubscriptionLog newsletterSubscriptionLog);

    }
}
