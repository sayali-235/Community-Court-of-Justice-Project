namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class AboutUsContent
    {
        public int AboutUsContentId { get; set; }

        public int AboutUsSectionId { get; set; } 

        public int LanguageId { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public string? ImagePath { get; set; }
        public int MenuId {  get; set; }

        public DateTime CreatedAt { get; set; }= DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; } = 1;

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; } 

        public virtual ICollection<AboutUsFile> AboutUsFiles { get; set; } = new List<AboutUsFile>();

        public virtual Menu Menu { get; set; } = null!;
        public virtual AboutUsSection AboutUsSection { get; set; } = null!;

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}
