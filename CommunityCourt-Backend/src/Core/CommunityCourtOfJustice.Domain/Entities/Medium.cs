using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Medium
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? File_Path { get; set; }

        public string? FileUrl { get; set; }

        public string File_Type { get; set; } = null!;

        public string? Description { get; set; }

        public int LanguageId { get; set; }

        public string Refrence_Type { get; set; } = null!;

        public int Refrence_Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateOnly? CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
        public int?DeletedBy { get; set; }
        public DateOnly?DeletedAt { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual Judge Refrence { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser?DeletedByNavigation { get; set; }
    }
}