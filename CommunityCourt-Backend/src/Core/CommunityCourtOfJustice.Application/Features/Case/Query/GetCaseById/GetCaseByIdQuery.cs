using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Query.GetCaseById
{
    public record GetCaseByIdQuery(int Id) : IRequest<CaseWithIdDto>;
}
