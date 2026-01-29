using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.PublicationDto
{
    public class GetPublicationDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public string? Type { get; set; }

        public string? FilePath { get; set; }

        public string? Description { get; set; }

        public int? LanguageId { get; set; }
        public string? LanguageName { get; set; }

        public DateOnly? PublicationDate { get; set; }
    }
}
