using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Domain.Entities
{
    public class NewsletterSubscriptionLog
    {
        public int Id { get; set; }
        public string EndUserName { get; set; }
        public string Email { get; set; }
        public int NewsAndUpdateId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now; 
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }


        public virtual NewsAndUpdate? NewsAndUpdate { get; set; } = null!;

    }
}