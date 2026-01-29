using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Command.UpdateStructureContent
{
    public record UpdateStructureContentCommand(int structureId, UpdateStructureContentDto updateStructureContentDto):IRequest<UpdateStructureContentDto>;
    
}
