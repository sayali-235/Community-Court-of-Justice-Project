using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Dtos.MultimediaDto
{
    public class UpdateMultimediaDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? FilePath { get; set; }
        public DateTime? EventDate { get; set; }

        public string? FileUrl { get; set; }

        public string? FileType { get; set; }  // Values: audio, video, pdf, image

        public int LanguageId { get; set; } 
        public DateTime? UpdatedAt { get; set; }=DateTime.Now;

        public int? UpdatedBy { get; set; } = 1;

        
    }
}
