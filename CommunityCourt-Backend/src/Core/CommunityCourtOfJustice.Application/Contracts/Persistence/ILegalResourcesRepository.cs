using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetAllLegalResources;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByPageType;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface ILegalResourcesRepository
    { 
        Task<LegalResource> AddLegalResourceAsync(LegalResource legalResource);
        Task<IEnumerable<LegalResource>> GetAllLegalResourceAsync(GetAllLegalResourceQuery request);
        Task<LegalResource> GetLegalResourceByIdAsync(int legalResourceid);
        Task<LegalResource> UpdateLegalResourceAsync(LegalResource legalResource);
        Task<bool> DeleteLegalResourceAsync(LegalResource legalResource);
        Task<IEnumerable<LegalResource>> GetContentByMenuIdAsync(int menuId, GetContentByMenuIdQuery request);
        Task<IEnumerable<LegalResource>> GetContentByPageTypeAsync(string pageType, GetContentByPageTypeQuery request);

    }
}
