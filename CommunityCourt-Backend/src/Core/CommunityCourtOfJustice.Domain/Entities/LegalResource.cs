using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class LegalResource
    {
        public int LegalResourceId { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public string? FileUrl { get; set; }

        public int LanguageId { get; set; }
        public int?MenuId { get; set; }
        public string? PageType { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; }

        // Navigation properties
        public virtual Language Language { get; set; } = null!;
        public virtual Menu Menu { get; set; } = null!;

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual AdminUser? DeletedByNavigation { get; set; }

    }
}