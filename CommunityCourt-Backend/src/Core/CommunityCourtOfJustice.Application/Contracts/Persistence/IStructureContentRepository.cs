using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetAllStructureContent;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetContentByStructureContentParentId;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IStructureContentRepository
    {
        Task<StructureContent> AddStructureContentAsync(StructureContent structureContent);
        Task<IEnumerable<GetAllStructureContentDto>> GetAllStructureContentAsync(GetAllStructureContentQuery request );
        Task<StructureContent> GetStructureContentByIdAsync(int structureContentId);
        Task<StructureContent> UpdateStructureContentAsync(StructureContent structureContent);
        Task<bool> DeleteStructureContentAsync(StructureContent structureContent);
        Task<IEnumerable<StructureContent>>GetContentByStructureContentParentId(int structureContentParentId);
    }
}
