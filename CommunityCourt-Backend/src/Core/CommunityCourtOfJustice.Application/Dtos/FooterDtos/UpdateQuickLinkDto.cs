using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class UpdateQuickLinkDto
    {
        public string? Title { get; set; }

        public string? Url { get; set; }

        public int LanguageId { get; set; }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; } = 1;
    }
}
