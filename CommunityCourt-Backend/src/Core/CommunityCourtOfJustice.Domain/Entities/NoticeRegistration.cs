using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{
    public partial class NoticeRegistration
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? FilePath { get; set; }

        public int CreatedBy { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language? Language { get; set; }

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}