using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.JudgeDto
{
    public class UpdateJudgeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Designation { get; set; }

        public string? JudgeType { get; set; }

        public string? Biography { get; set; }

        public string? ImageUrl { get; set; }

        public int? LanguageId { get; set; }

        //public int? UpdatedBy { get; set; } = 1;

        //public DateTime? UpdatedAt { get; set; }= DateTime.Now;
    }
}
