using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.AddCauseOrganogram
{
    public record AddCauseOrganogramCommand(AddCauseOrganogramDto addCauseOrganogramDto, string typeofPage):IRequest<AddCauseOrganogramDto>;
    
}
