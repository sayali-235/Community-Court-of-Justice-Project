using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto
{
    public class BrowseCaseDto
    {
        public int Id { get; set; }                     // Primary key
        public string Country { get; set; }              // Country field
        public int LanguageId { get; set; }              // Foreign key to Language table
        public string JudgeRapporteur { get; set; }      // JudgeRapporteur field

        public string? LanguageName { get; set; }
        public string? NatureOfCase { get; set; }

        // Audit Fields
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public int? DeletedBy { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public bool IsDeleted { get; set; }

    }
}
