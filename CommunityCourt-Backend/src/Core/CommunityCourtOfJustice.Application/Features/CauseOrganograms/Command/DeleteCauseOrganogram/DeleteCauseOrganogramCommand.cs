using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.DeleteCauseOrganogram
{
    public record DeleteCauseOrganogramCommand(int causeOrganogramId):IRequest<bool>;
    
}
