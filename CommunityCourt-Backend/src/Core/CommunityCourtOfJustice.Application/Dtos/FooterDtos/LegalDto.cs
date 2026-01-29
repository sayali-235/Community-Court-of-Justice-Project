using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class LegalDto
    {
        public int LegalId { get; set; }

        public string Title { get; set; } = null!;

        public string? Url { get; set; }

        public int LanguageId { get; set; }
        public LanguageDto? Language { get; set; } = null!;
    }
}
