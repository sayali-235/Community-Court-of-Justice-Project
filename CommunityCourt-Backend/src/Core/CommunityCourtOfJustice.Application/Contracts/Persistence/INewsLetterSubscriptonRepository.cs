using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface INewsLetterSubscriptonRepository
    {
        Task<NewsletterSubscription> SubscribeAsync(NewsletterSubscription newsletterSubscription);
        Task<NewsletterSubscription?> GetDeletedSubscriptionByEmailAsync(string email);
        Task<IEnumerable<NewsletterSubscription>> GetAllSubscriptionEmailsAsync(string searchTerm="");
        Task<bool> IsEmailSubscribedAsync(string email); 
        Task<NewsletterSubscription> GetNewsLetterSubscriptionByIdAsync(int newsLetterId);
        Task<NewsletterSubscription> UpdateNewsLetterSubscriptionAsync(NewsletterSubscription newsletterSubscription);
        Task<bool> DeleteSubscriptionAsync(NewsletterSubscription newsletterSubscription);
        Task<NewsletterSubscription?> GetSubscriptionByEmailAsync(string email);
        Task<List<NewsletterSubscription>> SearchAsync(GetAllSubscriptionsQuery request, CancellationToken cancellationToken);


    }
}
