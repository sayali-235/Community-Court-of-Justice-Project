namespace CommunityCourtOfJustice.Application.Dtos.AboutUsDto
{
    public class UpdateAboutUsContentDto
    {
        public int AboutUsContentId { get; set; }
        public int AboutUsSectionId { get; set; }
        public int LanguageId { get; set; }
        public int MenuId { get; set; }
        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public string? ImagePath { get; set; }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; } = 1;

    }
}
