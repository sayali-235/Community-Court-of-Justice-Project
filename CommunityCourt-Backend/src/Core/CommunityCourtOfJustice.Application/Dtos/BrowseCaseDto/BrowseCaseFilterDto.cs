using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto
{
    public class BrowseCaseFilterDto
    {
        public string? Country { get; set; }
        public int? LanguageId { get; set; }
        public string? NatureOfCase { get; set; }
        public DateTime? LodgementDateFrom { get; set; }
        public DateTime? LodgementDateTo { get; set; }
        public string? JudgeRapporteur { get; set; }
        public string? SearchKeyword { get; set; }
    }

}
