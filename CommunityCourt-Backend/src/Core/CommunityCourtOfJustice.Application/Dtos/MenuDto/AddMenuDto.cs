namespace CommunityCourtOfJustice.Application.Dtos.MenuDto
{
    public class AddMenuDto
    {
        public int MenuId{ get; set;}
        public int? LanguageId { get; set; } = 1;
        public string Title { get; set; } = string.Empty;
        public int? ParentMenuId { get; set; }
        public string? PageUrl { get; set; } = string.Empty;
        public string? AdminPageUrl { get; set; } = string.Empty;
        public int DisplayOrder
        {
            get; set;
        }
    }
}
