namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos {
    public class UpdateContactInfoDto {
        public int? ContactInfoId {
            get; set;
        }
        public string? Title {
            get; set;
        }
        public string? Address {
            get; set;
        }
        public string? Email {
            get; set;
        }
        public string? WebsiteLink {
            get; set;
        }
        public int LanguageId {
            get; set;
        }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; } = 1;
    }
}
