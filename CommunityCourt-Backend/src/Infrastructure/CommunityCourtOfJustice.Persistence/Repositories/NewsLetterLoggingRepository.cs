using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class NewsLetterLoggingRepository : INewsLetterLoggingRepository
    {
        readonly ApplicationDbContext _applicationDbContext;
        readonly ILoggedInUserService _loggedInUserService;
        public NewsLetterLoggingRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<bool> DeleteNewsLetterLogAsync(NewsletterSubscriptionLog newsletterSubscriptionLog)
        {
            newsletterSubscriptionLog.IsDeleted = true;
            newsletterSubscriptionLog.DeletedBy = int.Parse(_loggedInUserService.UserId);
            newsletterSubscriptionLog.DeletedAt = DateTime.Now;
            _applicationDbContext.NewsletterSubscriptionLogs.Update(newsletterSubscriptionLog);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NewsletterSubscriptionLog>> GetAllLoggsAsync(GetAllLogsQuery request)
        {

            var baseQuery = _applicationDbContext.NewsletterSubscriptionLogs
        .Where(c => c.IsDeleted == false)
        .Include(c => c.NewsAndUpdate)
        .OrderByDescending(c => c.CreatedAt)
        .Select(c => new NewsletterSubscriptionLog
        {
            Id = c.Id,
            EndUserName = c.EndUserName,
            Email = c.Email,
            NewsAndUpdateId = c.NewsAndUpdateId,
            CreatedAt = c.CreatedAt,
            IsDeleted = c.IsDeleted,
            NewsAndUpdate = c.NewsAndUpdate == null ? null : new NewsAndUpdate
            {
                Id = c.NewsAndUpdate.Id,
                Title = c.NewsAndUpdate.Title,
                Content = c.NewsAndUpdate.Content,
                Type = c.NewsAndUpdate.Type,
                LanguageId = c.NewsAndUpdate.LanguageId,
                CreatedAt = c.NewsAndUpdate.CreatedAt,
                CreatedBy = c.NewsAndUpdate.CreatedBy,
                UpdatedAt = c.NewsAndUpdate.UpdatedAt,
                UpdatedBy = c.NewsAndUpdate.UpdatedBy
            }
        }).AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<NewsletterSubscriptionLog, GetAllLogsQuery>(baseQuery, request);

            return await query.ToListAsync();
        }

        public async Task<NewsletterSubscriptionLog> GetNewsLetterLogByIdAsync(int newsLetterLogId)
        {
            return await _applicationDbContext.NewsletterSubscriptionLogs
                    .Where(v => !v.IsDeleted && v.Id == newsLetterLogId)
                    .Include(v => v.NewsAndUpdate)
                    .Select(c => new NewsletterSubscriptionLog
                    {
                        Id = c.Id,
                        EndUserName = c.EndUserName,
                        Email = c.Email,
                        NewsAndUpdateId = c.NewsAndUpdateId,
                        CreatedAt = c.CreatedAt,
                        IsDeleted = c.IsDeleted,
                        NewsAndUpdate = c.NewsAndUpdate == null ? null : new NewsAndUpdate
                        {
                            Id = c.NewsAndUpdate.Id,
                            Title = c.NewsAndUpdate.Title,
                            Content = c.NewsAndUpdate.Content,
                            Type = c.NewsAndUpdate.Type,
                            LanguageId = c.NewsAndUpdate.LanguageId,
                            CreatedAt = c.NewsAndUpdate.CreatedAt,
                            CreatedBy = c.NewsAndUpdate.CreatedBy,
                            UpdatedAt = c.NewsAndUpdate.UpdatedAt,
                            UpdatedBy = c.NewsAndUpdate.UpdatedBy
                        }
                    })
                    .FirstOrDefaultAsync();
        }
    }
}
