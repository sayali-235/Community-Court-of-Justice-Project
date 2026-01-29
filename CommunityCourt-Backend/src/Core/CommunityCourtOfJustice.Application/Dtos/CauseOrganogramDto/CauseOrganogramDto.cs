using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto
{
    public class CauseOrganogramDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? TypeOfPage { get; set; }

        public string? FilePath { get; set; }

        public int LanguageId { get; set; }
        public string? LanguageName { get; set; }
    }
}
