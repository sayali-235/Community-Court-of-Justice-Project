using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class SocialMediaLink
    {
        public int SocialMediaLinkId { get; set; }

        public string PlatformName { get; set; } = null!;

        public string IconPath { get; set; } = null!;

        public string? PlatformUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime DeletedAt { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser?DeletedByNavigation { get; set; }
    }
}