using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Dtos.StructureContentDto
{
    public class AddStructureContentDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? ImagePath { get; set; }
        public int ? StructureContentParentId { get; set; }
        public string? PageUrl {  get; set; }

        public string? PlanningMonitoringAndInformation { get; set; }

        public string? CommunicationAndInformation { get; set; } 
    }
}
