namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class AddContactInfoDto
    {
        public string? Title { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string? WebsiteLink { get; set; }

        public int LanguageId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CreatedBy { get; set; } = 1;
    }
}
