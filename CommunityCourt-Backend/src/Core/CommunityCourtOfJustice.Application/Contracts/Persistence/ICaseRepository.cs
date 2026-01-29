using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface ICaseRepository
    {
        Task<IEnumerable<Case>> GetAllCasesAsync(GetAllCasesQuery request, CancellationToken cancellationToken);
        Task<Case> GetCaseByIdAsync(int id);
        Task<Case> AddAsync(Case caseEntity);
        Task<Case> UpdateAsync(Case caseEntity);
        Task<bool> DeleteAsync(int id);
    }

}
