namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class UpdateLegalDto
    {
        public int LegalId { get; set; }

        public string Title { get; set; } = null!;

        public string? Url { get; set; }

        public int LanguageId { get; set; }

        public DateTime? UpdatedAt { get; set; } = DateTime.Now;

        public int? UpdatedBy { get; set; } = 1;
    }
}
