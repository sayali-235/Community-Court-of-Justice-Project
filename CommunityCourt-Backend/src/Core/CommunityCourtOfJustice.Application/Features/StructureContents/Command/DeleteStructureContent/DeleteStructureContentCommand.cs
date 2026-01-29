using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Command.DeleteStructureContent
{
    public record DeleteStructureContentCommand(int structureId):IRequest<bool>;
    
}
