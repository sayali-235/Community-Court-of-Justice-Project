using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetAllNewsAndUpdates;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface INewsAndUpdatesRepository
    {
        // Create
        Task<int> AddAsync(NewsAndUpdate newsItem, CancellationToken cancellationToken = default);

        // Read
        Task<NewsAndUpdate?> GetByIdAsync(int id, CancellationToken cancellationToken = default); // for internal updates
        Task<NewsAndUpdatesDto?> GetDtoByIdAsync(int id, CancellationToken cancellationToken = default); // for display
        //Task<List<NewsAndUpdatesDto>> GetLatestNewsAsync(int take = 1000, CancellationToken cancellationToken = default);
        Task<List<NewsAndUpdatesDto>> GetLatestNewsAsync(GetAllNewsAndUpdatesQuery request, CancellationToken cancellationToken=default);
        Task<IEnumerable<NewsAndUpdate>> GetNewsByTypeAsync(string type);

        // Update
        Task UpdateAsync(NewsAndUpdate newsItem, CancellationToken cancellationToken = default);

        // Delete (Soft Delete)
        Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);

    }
}
