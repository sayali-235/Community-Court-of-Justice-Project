using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.StructureContentDto
{
    public class UpdateStructureContentDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? ImagePath { get; set; }

        public string? PlanningMonitoringAndInformation { get; set; }

        public string? CommunicationAndInformation { get; set; } 

        //public DateTime? UpdatedAt { get; set; }= DateTime.Now;

        //public int? UpdatedBy { get; set; } = 1; 
    }
}
