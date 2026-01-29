using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class QuickLink
    {
        public int QuickLinkId { get; set; }

        public string Title { get; set; } = null!;

        public string? Url { get; set; }

        public int LanguageId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; } = 1;

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}