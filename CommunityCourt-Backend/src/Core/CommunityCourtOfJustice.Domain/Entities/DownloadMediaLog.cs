namespace CommunityCourtOfJustice.Domain.Entities
{
    public class DownloadMediaLog
    {
        public int UserId { get; set; }
        public string Email { get; set;}
        public string FilePath { get; set;}
        public DateTime DownloadedAt { get; set; }
    }
}
