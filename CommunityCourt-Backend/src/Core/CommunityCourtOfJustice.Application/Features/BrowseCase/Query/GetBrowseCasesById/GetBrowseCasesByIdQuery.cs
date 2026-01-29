using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesById
{
    public record GetBrowseCasesByIdQuery(int Id) : IRequest<BrowseCaseDto>;
}
