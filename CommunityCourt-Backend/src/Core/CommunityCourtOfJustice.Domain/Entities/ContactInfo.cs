namespace CommunityCourtOfJustice.Domain.Entities
{
    public partial class ContactInfo
    {
        public int ContactInfoId { get; set; }

        public string? Title { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string? WebsiteLink { get; set; }

        public int LanguageId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
        public int ? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser?DeletedByNavigation { get; set; }
    }
}