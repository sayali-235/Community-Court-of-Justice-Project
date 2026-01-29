using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetAllBrowseCases;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IBrowseCaseRepository
    {

        //Task<IEnumerable<BrowseCase>> GetAllCasesAsync();

        Task<IEnumerable<BrowseCase>> GetAllCasesAsync(GetAllBrowseCasesQuery request, CancellationToken cancellationToken);
        Task<BrowseCase> GetCaseByIdAsync(int id);
        Task CreateBrowseCaseAsync(BrowseCase browseCase);
        Task UpdateBrowseCaseAsync(BrowseCase browseCase);
        Task DeleteBrowseCaseAsync(int id);

    }
}
