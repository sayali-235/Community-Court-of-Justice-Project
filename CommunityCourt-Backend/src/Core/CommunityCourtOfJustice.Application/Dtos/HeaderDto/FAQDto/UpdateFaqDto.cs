namespace CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto
{
    public class UpdateFaqDto
    {
        public int FAQId { get; set; }
        public int LanguageId { get; set; }
        public string Question { get; set; } = null!;

        public string Answer { get; set; } = null!;

        public int? UpdatedBy { get; set; } = 1;

        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
    }
}
