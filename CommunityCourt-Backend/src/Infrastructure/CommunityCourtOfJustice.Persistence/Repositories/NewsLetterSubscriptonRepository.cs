using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class NewsLetterSubscriptonRepository : INewsLetterSubscriptonRepository
    {
        readonly ApplicationDbContext _applicationDbContext;
        readonly ILoggedInUserService _loggedInUserService;

        public NewsLetterSubscriptonRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<NewsletterSubscription> SubscribeAsync(NewsletterSubscription newsletterSubscription)
        {

            newsletterSubscription.CreatedAt = DateTime.Now;
            await _applicationDbContext.NewsletterSubscriptions.AddAsync(newsletterSubscription);
            await _applicationDbContext.SaveChangesAsync();
            return newsletterSubscription;
        }

        public async Task<IEnumerable<NewsletterSubscription>> GetAllSubscriptionEmailsAsync(string searchTerm = "")
        {
            return await _applicationDbContext.NewsletterSubscriptions
                .Where(c => c.IsDeleted == false)
                .Where(p => p.Name.Contains(searchTerm) || p.Email.Contains(searchTerm))
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }


        public async Task<NewsletterSubscription> UpdateNewsLetterSubscriptionAsync(NewsletterSubscription newsletterSubscription)
        {
            _applicationDbContext.NewsletterSubscriptions.Update(newsletterSubscription);
            await _applicationDbContext.SaveChangesAsync();
            return newsletterSubscription;
        }

        public async Task<NewsletterSubscription> GetNewsLetterSubscriptionByIdAsync(int newsLetterId)
        {
            return await _applicationDbContext.NewsletterSubscriptions.Where(v => v.IsDeleted == false && v.SubscriptionId == newsLetterId).FirstOrDefaultAsync();
        }

        public async Task<bool> IsEmailSubscribedAsync(string email)
        {
            return await _applicationDbContext.NewsletterSubscriptions
            .AnyAsync(n => n.Email == email && !n.IsDeleted);
        }
        public async Task<bool> DeleteSubscriptionAsync(NewsletterSubscription newsletterSubscription)
        {
            newsletterSubscription.IsDeleted = true;
            newsletterSubscription.DeletedAt = DateTime.Now;
            newsletterSubscription.DeletedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.NewsletterSubscriptions.Update(newsletterSubscription);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<NewsletterSubscription?> GetDeletedSubscriptionByEmailAsync(string email)
        {
            return await _applicationDbContext.NewsletterSubscriptions
                .FirstOrDefaultAsync(n => n.Email == email && n.IsDeleted);
        }

        public async Task<NewsletterSubscription?> GetSubscriptionByEmailAsync(string email)
        {
            return await _applicationDbContext.NewsletterSubscriptions
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<List<NewsletterSubscription>> SearchAsync(GetAllSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            //var query = _applicationDbContext.NewsletterSubscriptions.AsQueryable();

            //if (!string.IsNullOrWhiteSpace(request.Name))
            //    query = query.Where(v => v.Name.Contains(request.Name));

            //if (!string.IsNullOrWhiteSpace(request.Email))
            //    query = query.Where(v => v.Email.Contains(request.Email));

            //return await query
            //        .Where(c => c.IsDeleted == false) 
            //        .ToListAsync(cancellationToken);

            var baseQuery = _applicationDbContext.NewsletterSubscriptions
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<NewsletterSubscription, GetAllSubscriptionsQuery>(baseQuery, request);

            return await query.ToListAsync(cancellationToken);
        }
    }
}
