namespace CommunityCourtOfJustice.Domain.Entities
{
    public partial class Multimedium
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? FilePath { get; set; }

        public string? FileUrl { get; set; }

        public string? FileType { get; set; }  // Values: audio, video, pdf, image

        public int LanguageId { get; set; }
        public DateTime? EventDate { get; set; }

        public DateTime CreatedAt { get; set; }=DateTime.Now;

        public int CreatedBy { get; set; } = 1;

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; }

        // Navigation Properties
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual AdminUser? DeletedByNavigation { get; set; }

        public virtual Language Language { get; set; } = null!;
    }
}
