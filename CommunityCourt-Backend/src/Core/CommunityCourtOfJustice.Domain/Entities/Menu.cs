namespace CommunityCourtOfJustice.Domain.Entities {

    public partial class Menu {
        public int MenuId {
            get; set;
        }

        public int? ParentMenuId {
            get; set;
        }

        public string? PageUrl { get; set; } = null!;
        public string? AdminPageUrl {
            get; set;
        }

        public string Title { get; set; } = null!;

        public int DisplayOrder {
            get; set;
        }

        public int LanguageId { get; set; } = 1;
        
        public int CreatedBy { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? UpdatedBy {
            get; set;
        }

        public DateTime? UpdatedAt {
            get; set;
        }

        public bool IsDeleted {
            get; set;
        }

     //   public virtual ICollection<AboutUsContent> AboutUsContents { get; set; } = new List<AboutUsContent>();

        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual ICollection<Menu> InverseParentMenu { get; set; } = new List<Menu>();

        public virtual Menu? ParentMenu {
            get; set;
        }

        public virtual AdminUser? UpdatedByNavigation {
            get; set;
        }

        public virtual Language Language { get; set; } = null!;
    }
}