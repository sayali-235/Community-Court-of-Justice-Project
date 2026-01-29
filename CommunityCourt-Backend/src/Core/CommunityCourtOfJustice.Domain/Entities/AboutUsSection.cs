namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class AboutUsSection
    {
        public int AboutUsSectionId { get; set; }

        public string SectionName { get; set; } = null!;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; }=DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; } = 1;

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public virtual ICollection<AboutUsContent> AboutUsContents { get; set; } = new List<AboutUsContent>();

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
    }
}