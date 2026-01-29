using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface ICauseOrganogramRepository
    {
        Task<CauseOrganogram> AddCauseOrganogramAsync(CauseOrganogram  causeOrganogram, string typeofPage);
        Task<IEnumerable<CauseOrganogram>>GetContentByTypeofPageAsync(string typeOfPage, GetContentByTypeofPageQuery request); 
        Task<CauseOrganogram> GetCauseOrganogramByIdAsync(int causeOrganogramId);
        Task<CauseOrganogram> UpdateCauseOrganogramAsync(CauseOrganogram causeOrganogram);
        Task<bool> DeleteCauseOrganogramAsync(CauseOrganogram causeOrganogram);
    }
}
