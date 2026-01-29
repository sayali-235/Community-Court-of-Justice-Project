using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.AddLegalResources
{
    public record AddLegalResourceCommand(AddLegalResourceDto addLegalResourceDto) :IRequest<AddLegalResourceDto>;
    
}
