using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.MultimediaDto
{
    public class AddMultimediaDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? FilePath { get; set; }
        public DateTime? EventDate { get; set; }

        public string? FileUrl { get; set; }

        public string? FileType { get; set; }  // Values: audio, video, pdf, image

        public int LanguageId { get; set; }
    }
}
