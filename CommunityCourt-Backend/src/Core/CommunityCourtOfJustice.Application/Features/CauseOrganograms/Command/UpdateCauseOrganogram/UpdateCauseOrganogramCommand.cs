using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.UpdateCauseOrganogram
{
    public record UpdateCauseOrganogramCommand(int causeOrganogramId,UpdateCauseOrganogramDto updateCauseOrganogramDto):IRequest<UpdateCauseOrganogramDto>;
     
}
