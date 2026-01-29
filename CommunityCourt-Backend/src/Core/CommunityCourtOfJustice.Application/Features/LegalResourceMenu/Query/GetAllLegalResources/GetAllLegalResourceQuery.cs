using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetAllLegalResources
{
    public record GetAllLegalResourceQuery:IRequest<IEnumerable<LegalResourceDto>>
    {
        public int? LanguageId { get; set; }
        public string? Title { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }

}
