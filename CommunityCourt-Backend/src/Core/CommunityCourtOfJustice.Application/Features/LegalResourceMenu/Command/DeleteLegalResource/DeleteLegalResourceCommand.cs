using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.DeleteLegalResource
{
    public record DeleteLegalResourceCommand(int legalResourceId):IRequest<bool>;
    
}
