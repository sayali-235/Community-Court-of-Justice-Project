using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class ContactInfoDto
    {
        public int ContactInfoId
        {
            get; set;
        }

        public string? Title
        {
            get; set;
        }

        public string? Address
        {
            get; set;
        }

        public string? Email
        {
            get; set;
        }

        public string? WebsiteLink
        {
            get; set;
        }

        public int LanguageId
        {
            get; set;
        }

        public LanguageDto? Language { get; set; } = null!;
    }
}
