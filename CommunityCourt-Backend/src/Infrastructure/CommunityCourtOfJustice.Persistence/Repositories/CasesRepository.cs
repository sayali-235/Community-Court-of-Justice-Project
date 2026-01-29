using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class CasesRepository : ICaseRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoggedInUserService _loggedInUserService;

        public CasesRepository(ApplicationDbContext context, ILoggedInUserService loggedInUserService)
        {
            _context = context;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<IEnumerable<Case>> GetAllCasesAsync(GetAllCasesQuery request, CancellationToken cancellationToken)
        {
            var baseQuery = _context.Cases
        .Where(c => !c.IsDeleted)
        .Include(c =>c.Language)
        .Include(c => c.CreatedByNavigation)
        .Include(c => c.UpdatedByNavigation)
        .AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<Case, GetAllCasesQuery>(baseQuery, request);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Case> GetCaseByIdAsync(int id)
        {
            return await _context.Cases
                .Where(c => !c.IsDeleted && c.Id == id)
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.UpdatedByNavigation)
                .FirstOrDefaultAsync();
        }


        // Add a new case
        public async Task<Case> AddAsync(Case caseEntity)
        {


            caseEntity.CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                caseEntity.CreatedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }
            _context.Cases.Add(caseEntity);
            await _context.SaveChangesAsync();
            return caseEntity;
        }



        public async Task<Case> UpdateAsync(Case caseEntity)
        {
            var languageExists = await _context.Languages.AnyAsync(l => l.Id == caseEntity.LanguageId);
            if (!languageExists)
            {
                throw new Exception($"Invalid LanguageId: {caseEntity.LanguageId} not found in Languages table");
            }
            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                caseEntity.UpdatedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }
            caseEntity.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            _context.Cases.Update(caseEntity);
            await _context.SaveChangesAsync();
            return caseEntity;
        }


        // Soft delete a case
        public async Task<bool> DeleteAsync(int id)
        {
            var caseEntity = await GetCaseByIdAsync(id);
            if (caseEntity == null) return false;

            caseEntity.IsDeleted = true;
            caseEntity.DeletedAt = DateTime.Now;

            if (int.TryParse(_loggedInUserService.UserId, out int userId))
            {
                caseEntity.DeletedBy = userId;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid or missing user ID.");
            }
            _context.Cases.Update(caseEntity);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
