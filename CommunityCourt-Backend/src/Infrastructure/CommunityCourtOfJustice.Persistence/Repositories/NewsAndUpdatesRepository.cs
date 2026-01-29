using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetAllNewsAndUpdates;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class NewsAndUpdatesRepository : INewsAndUpdatesRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly ILoggedInUserService _loggedInUserService;


        public NewsAndUpdatesRepository(ApplicationDbContext context, INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, ILoggedInUserService loggedInUserService)
        {
            _context = context;
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _loggedInUserService = loggedInUserService;
        }

        // Create
        public async Task<int> AddAsync(NewsAndUpdate newsItem, CancellationToken cancellationToken = default)
        {
            newsItem.CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            // Set user ID for both DeletedBy and UpdatedBy

            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                newsItem.CreatedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }
            await _context.NewsAndUpdates.AddAsync(newsItem, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            int fid = newsItem.Id;

            var subscribers = await _newsLetterSubscriptonRepository.GetAllSubscriptionEmailsAsync();

            var logEntries = subscribers.Select(email => new NewsletterSubscriptionLog
            {
                Email = email.Email,
                EndUserName = email.Name,
                NewsAndUpdateId = fid,
            }).AsEnumerable();


            await _context.NewsletterSubscriptionLogs.AddRangeAsync(logEntries);
            await _context.SaveChangesAsync(cancellationToken);
            return newsItem.Id;
        }
        //filter by type
        public async Task<IEnumerable<NewsAndUpdate>> GetNewsByTypeAsync(string type)
        {
            return await _context.NewsAndUpdates
                .Where(n => !n.IsDeleted && n.Type == type)
                .ToListAsync();

        }
        // Read by Id (entity)
        public async Task<NewsAndUpdate?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.NewsAndUpdates
                .FirstOrDefaultAsync(n => n.Id == id && !n.IsDeleted, cancellationToken);
        }

        // Read by Id (DTO)
        public async Task<NewsAndUpdatesDto?> GetDtoByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.NewsAndUpdates
                .Where(n => n.Id == id && !n.IsDeleted)
                .Select(n => new NewsAndUpdatesDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    Type = n.Type,
                    IsDeleted=n.IsDeleted,
                    LanguageId = n.LanguageId,
                    CreatedAt = n.CreatedAt,
                    CreatedBy = n.CreatedBy,
                    UpdatedAt = n.UpdatedAt,
                    UpdatedBy = n.UpdatedBy,
                    FilePath = n.FilePath,
                    FileType = n.FileType,
                    MaintenanceAlertStartDate=n.MaintenanceAlertStartDate,
                    MaintenanceAlertEndDate=n.MaintenanceAlertEndDate,
                    
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Get All / Latest News
        //public async Task<List<NewsAndUpdatesDto>> GetLatestNewsAsync(int take = 1000, CancellationToken cancellationToken = default)
        //{
        //    return await _context.NewsAndUpdates
        //        .Where(n => !n.IsDeleted)
        //        .OrderByDescending(n => n.CreatedAt)
        //        .Take(take)
        //        .Select(n => new NewsAndUpdatesDto
        //        {
        //            Id = n.Id,
        //            Title = n.Title,
        //            Content = n.Content,
        //            Type = n.Type,
        //            LanguageId = n.LanguageId,
        //            CreatedAt = n.CreatedAt,
        //            CreatedBy = n.CreatedBy,
        //            UpdatedAt = n.UpdatedAt,
        //            UpdatedBy = n.UpdatedBy,
        //            FilePath = n.FilePath,
        //            FileType = n.FileType,
        //            MaintenanceAlertStartDate = n.MaintenanceAlertStartDate,
        //            MaintenanceAlertEndDate = n.MaintenanceAlertEndDate,
        //        })
        //        .ToListAsync(cancellationToken);
        //}


        public async Task<List<NewsAndUpdatesDto>> GetLatestNewsAsync(GetAllNewsAndUpdatesQuery request, CancellationToken cancellationToken)
        {
            var baseQuery = _context.NewsAndUpdates
                .Where(n => !n.IsDeleted)
                .Include(n => n.Language) // if needed
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<NewsAndUpdate, GetAllNewsAndUpdatesQuery>(baseQuery, request);

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NewsAndUpdatesDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    Type = n.Type,
                    LanguageId = n.LanguageId,
                    LanguageName = n.Language != null ? n.Language.Name : null, 

                    CreatedAt = n.CreatedAt,
                    CreatedBy = n.CreatedBy,
                    UpdatedAt = n.UpdatedAt,
                    UpdatedBy = n.UpdatedBy,
                    FilePath = n.FilePath,
                    FileType = n.FileType,
                    MaintenanceAlertStartDate = n.MaintenanceAlertStartDate,
                    MaintenanceAlertEndDate = n.MaintenanceAlertEndDate,
                })
                .ToListAsync(cancellationToken);
        }

        // Update
        public async Task UpdateAsync(NewsAndUpdate newsItem, CancellationToken cancellationToken)
        {
            newsItem.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            // Get the logged-in user's ID
            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                newsItem.UpdatedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }
            _context.NewsAndUpdates.Update(newsItem);
            await _context.SaveChangesAsync();
             
        }

        // Soft Delete
        public async Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await _context.NewsAndUpdates.FindAsync(id);
            if (item == null)
            {
                return; // Or throw exception if preferred
            }
            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                item.DeletedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }

            item.DeletedAt = DateTime.UtcNow;
            item.IsDeleted = true;

            _context.NewsAndUpdates.Update(item);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
