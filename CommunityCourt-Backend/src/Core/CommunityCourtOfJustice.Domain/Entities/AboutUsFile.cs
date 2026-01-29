namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class AboutUsFile
    {
        public int AboutUsFileId { get; set; }

        public int AboutUsContentId { get; set; }

        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public int? UploadedBy { get; set; }

        public DateTime? UploadedAt { get; set; }

        public bool IsDeleted { get; set; }

        public virtual AboutUsContent AboutUsContent { get; set; } = null!;

        public virtual AdminUser? UploadedByNavigation { get; set; }
    }
}