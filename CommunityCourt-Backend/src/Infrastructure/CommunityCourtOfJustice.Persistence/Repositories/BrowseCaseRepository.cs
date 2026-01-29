using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetAllBrowseCases;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class BrowseCaseRepository :IBrowseCaseRepository
    {
        private readonly ApplicationDbContext _context;

        public BrowseCaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Get all browse cases
        //public async Task<IEnumerable<BrowseCase>> GetAllCasesAsync()
        //{
        //    //return await _context.BrowseCases.Include(b => b.Language).ToListAsync();
        //    return await _context.BrowseCases
        //.Include(b => b.Language)
        //.Where(b => !b.IsDeleted)
        //.ToListAsync();
        //}

        public async Task<IEnumerable<BrowseCase>> GetAllCasesAsync(GetAllBrowseCasesQuery request, CancellationToken cancellationToken)
        {
            var baseQuery = _context.BrowseCases
                .Where(b => !b.IsDeleted)
                .Include(b => b.Language)
                .Include(b => b.CreatedByNavigation)
                .Include(b => b.UpdatedByNavigation)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<BrowseCase, GetAllBrowseCasesQuery>(baseQuery, request);

            return await query.ToListAsync(cancellationToken);
        }


        // Get a specific browse case by ID
        public async Task<BrowseCase> GetCaseByIdAsync(int id)
        {
            return await _context.BrowseCases
        .Include(b => b.Language)
        .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
        }

        // Create a new browse case
        public async Task CreateBrowseCaseAsync(BrowseCase browseCase)
        {
            await _context.BrowseCases.AddAsync(browseCase);
            await _context.SaveChangesAsync();
        }

        // Update an existing browse case
        public async Task UpdateBrowseCaseAsync(BrowseCase browseCase)
        {
            _context.BrowseCases.Update(browseCase);
            await _context.SaveChangesAsync();
        }

        // Delete a browse case by ID
        public async Task DeleteBrowseCaseAsync(int id)
        {
            var browseCase = await GetCaseByIdAsync(id);

            if (browseCase != null)
            {
                //_context.BrowseCases.Remove(browseCase);
                browseCase.IsDeleted = true;
                browseCase.DeletedAt = DateTime.UtcNow;
                //browseCase.DeletedBy = admin;

                await _context.SaveChangesAsync();
            }
        }
    }
}
