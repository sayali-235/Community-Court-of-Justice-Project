using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetCauseOrganogramById
{
    public record GetCauseOrganogramByIdQuery(int causeOrganogramId):IRequest<CauseOrganogramDto>;
  
}
