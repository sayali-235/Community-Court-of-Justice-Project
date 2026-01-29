namespace CommunityCourtOfJustice.Application.Dtos.AboutUsDto
{
    public class AboutUsDto
    {
        public int AboutUsContentId { get; set; }
        public int AboutUsSectionId { get; set; }
        public int MenuId {  get; set; }
        public int LanguageId { get; set; }
        public string Title { get; set; } 

        public string? Content { get; set; }

        public string? ImagePath { get; set; }
        public string? LanguageName { get; set; }
    }
}
