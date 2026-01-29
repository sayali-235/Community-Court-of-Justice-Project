using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage
{
    public record GetContentByTypeofPageQuery(string typeofPage):IRequest<IEnumerable<CauseOrganogramDto>>
    {
        public int? LanguageId { get; set; }

        public string? Title { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }

}
