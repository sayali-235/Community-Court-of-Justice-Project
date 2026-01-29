using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.LegalResourceDto
{
    public class LegalResourceDto
    {
        public int LegalResourceId { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public string? FileUrl { get; set; }

        public int? LanguageId { get; set; }
        public string? LanguageName { get; set; }
        public int ?MenuId { get; set; }
        public string? PageType {  get; set; }
        
    }
}
