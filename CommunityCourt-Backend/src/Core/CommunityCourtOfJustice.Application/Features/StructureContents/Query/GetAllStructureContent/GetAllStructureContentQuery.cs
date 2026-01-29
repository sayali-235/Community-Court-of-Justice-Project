using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetAllStructureContent
{
    public record GetAllStructureContentQuery : IRequest<IEnumerable<GetAllStructureContentDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId
        {
            get; set;
        }
        public string? PlanningMonitoringAndInformation { get; set; }

        public string? CommunicationAndInformation { get; set; }
        public string? isBackendApiCall { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    }

}
