namespace CommunityCourtOfJustice.Application.Dtos.MenuDto {
    public class UpdateMenuDto {
        public int MenuId {
            get; set;
        }
        public int? LanguageId {
            get; set;
        }
        public string Title { get; set; } = string.Empty;
        public string? PageUrl { get; set; } = string.Empty;
        public string? AdminPageUrl { get; set; } = string.Empty;
        public int DisplayOrder {
            get; set;
        }
        public int? UpdatedBy { get; set; } = 1;
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
    }
}
