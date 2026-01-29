namespace CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration
{
    public class NoticeOfRegistrationDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? FilePath { get; set; }
        public string? LanguageName { get; set; }
    }
}
