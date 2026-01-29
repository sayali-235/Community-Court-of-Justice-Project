using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.JudgeDto
{
    public class JudgeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Designation { get; set; }

        public string? JudgeType { get; set; }

        public string? Biography { get; set; }

        public string? ImageUrl { get; set; }

        public int? LanguageId { get; set; }
        public string? LanguageName { get; set; }



    }
}
