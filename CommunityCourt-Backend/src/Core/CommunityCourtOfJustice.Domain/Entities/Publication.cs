using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Publication
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Type { get; set; }

        public string? FilePath { get; set; }

        public string? Description { get; set; }

        public int LanguageId { get; set; }

        public DateOnly? PublicationDate { get; set; }

        public DateOnly? CreatedDate { get; set; }

        public int CreatedBy { get; set; } = 1;

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
        public int?DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual Language? Language { get; set; }
        public virtual AdminUser? DeletedByNavigation {  get; set; }


    }
}