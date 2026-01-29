using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class NewsAndUpdate
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int LanguageId { get; set; }

        public string Type { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public DateOnly? CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public int CreatedBy { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public string? FileType { get; set; }  // Values: audio, video, pdf, image

        public string? FilePath { get; set; }  // Path to the uploaded file

        public DateTime? DeletedAt { get; set; }            

        public int? DeletedBy { get; set; }

        public DateTime? MaintenanceAlertStartDate { get; set; }
        public DateTime? MaintenanceAlertEndDate { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual AdminUser? DeletedByNavigation { get; set; } // ✅ New
        public virtual ICollection<NewsletterSubscriptionLog>? NewsletterSubscriptionLog { get; set; }

    }
}