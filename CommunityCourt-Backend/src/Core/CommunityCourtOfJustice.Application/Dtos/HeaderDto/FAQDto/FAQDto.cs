namespace CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto
{
    public class FAQDto
    {
        public int FAQId { get; set; }
        public int LanguageId { get; set; }

        public string Question { get; set; } = null!;

        public string Answer { get; set; } = null!;

        public int CreatedBy { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? LanguageName { get; set; }

    }
}
