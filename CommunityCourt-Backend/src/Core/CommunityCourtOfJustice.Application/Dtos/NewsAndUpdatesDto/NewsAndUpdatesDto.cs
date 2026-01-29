using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto
{
    public class NewsAndUpdatesDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public string Type { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public int? LanguageId { get; set; }

        public string? LanguageName { get; set; }

        public DateOnly? CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public string? FileType { get; set; }  // Values: audio, video, pdf, image

        public string? FilePath { get; set; }  // Path to the uploaded file

        public DateTime? DeletedAt { get; set; }            // ✅ New

        public int? DeletedBy { get; set; }

        public DateTime? MaintenanceAlertStartDate { get; set; }
        public DateTime? MaintenanceAlertEndDate { get; set; }


        // ✅ New property for file upload
        public IFormFile? File { get; set; }
    }
}
