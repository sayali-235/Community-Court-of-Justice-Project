using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetContentByStructureContentParentId
{
    public record GetContentByStructureContentParentIdQuery(int strucutureContentParentId):IRequest<IEnumerable<GetContentByStrucutreContentParentIdDto>>;

   
}
