namespace CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration
{
    public class UpdateNoticeOfRegistrationDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? FilePath { get; set; }

        public int? UpdatedBy { get; set; } = 1;

        public DateTime? UpdatedAt { get; set; }= DateTime.Now;

    }
}
