using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Judge
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Designation { get; set; }

        public string? JudgeType { get; set; }

        public string? Biography { get; set; }

        public string? ImageUrl { get; set; }

        public int LanguageId { get; set; }

        public int CreatedBy { get; set; } 

        public DateTime CreatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime?DeletedAt { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language? Language { get; set; }

        public virtual ICollection<Medium> Media { get; set; } = new List<Medium>();

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}