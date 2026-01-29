using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.LegalResourceDto
{
    public class UpdateLegalResourceDto
    {
        public int LegalResourceId { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public string? FileUrl { get; set; }

        public IFormFile? File { get; set; }

        public int? LanguageId { get; set; }
        public int? MenuId { get; set; }
        public string? PageType { get; set; }
    }
}
