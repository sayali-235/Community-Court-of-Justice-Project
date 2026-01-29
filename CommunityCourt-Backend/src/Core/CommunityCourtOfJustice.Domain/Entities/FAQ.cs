namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class FAQ
    {
        public int FAQId { get; set; }

        public int LanguageId { get; set; }

        public string Question { get; set; } 

        public string Answer { get; set; } 

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? DeletedBy { get; set; }

        public DateTime? DeletedAt { get; set; }

        public bool IsDeleted { get; set; }

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
        public virtual Language Language { get; set; } = null!;
    }
}