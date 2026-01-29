using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.StructureContentDto
{
    public class GetContentByStrucutreContentParentIdDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? ImagePath { get; set; }
        public int? StructureContentParentId { get; set; }
        public string? PageUrl { get; set; }
    }
}
