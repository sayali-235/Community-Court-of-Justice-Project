namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class CauseOrganogram
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? TypeOfPage { get; set; }

        public string? FilePath { get; set; }

        public int LanguageId { get; set; }

        public int CreatedBy { get; set; } 

        public int? UpdatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int?  DeletedBy { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}
