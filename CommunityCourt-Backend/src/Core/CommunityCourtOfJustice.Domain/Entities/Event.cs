using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int Case_Id { get; set; }

        public int LanguageId { get; set; }

        public string Event_Type { get; set; } = null!;
        public DateTime? EventDate { get; set; }
        public bool IsDeleted { get; set; }

        public DateOnly CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
        public int?DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        

        public string? FileUrl { get; set; }


        public virtual Case Case { get; set; } = null!;

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}