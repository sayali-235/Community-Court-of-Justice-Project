using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesByFilter
{
    public record GetBrowseCasesByFilterQuery(BrowseCaseFilterDto Filter) : IRequest<List<CaseDto>>;
}
