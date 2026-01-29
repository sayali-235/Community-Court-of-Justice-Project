using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class CauseOrganogramRepository : ICauseOrganogramRepository
    {
        private readonly ILoggedInUserService _loggedInUserService;
        private readonly ApplicationDbContext _applicationDbContext;
        public CauseOrganogramRepository(ApplicationDbContext applicationDbContext,ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<CauseOrganogram> AddCauseOrganogramAsync(CauseOrganogram causeOrganogram, string typeofPage)
        {
            causeOrganogram.CreatedAt = DateTime.Now;
            causeOrganogram.CreatedBy=int.Parse(_loggedInUserService.UserId);
            causeOrganogram.TypeOfPage = typeofPage;
            await _applicationDbContext.CauseOrganograms.AddAsync(causeOrganogram);
            await _applicationDbContext.SaveChangesAsync();
            return causeOrganogram; 
        }
        public async Task<IEnumerable<CauseOrganogram>> GetContentByTypeofPageAsync(string typeOfPage, GetContentByTypeofPageQuery request)
        {
            var baseQuery =   _applicationDbContext.CauseOrganograms.Include(x=>x.Language).Where(c => c.TypeOfPage == typeOfPage && c.IsDeleted== false).AsQueryable();
             var query= DynamicSearchHelper.ApplyDynamicFilters<CauseOrganogram,GetContentByTypeofPageQuery>(baseQuery, request);
            return await query.ToListAsync(); 
        }

        public async Task<CauseOrganogram> GetCauseOrganogramByIdAsync(int causeOrganogramId)
        { 
            var content = await _applicationDbContext.CauseOrganograms.FindAsync(causeOrganogramId);
            return content;
        }

        public async Task<CauseOrganogram> UpdateCauseOrganogramAsync(CauseOrganogram causeOrganogram)
        { 
            causeOrganogram.UpdatedAt = DateTime.UtcNow;
            causeOrganogram.UpdatedBy=int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.CauseOrganograms.Update(causeOrganogram);
            await _applicationDbContext.SaveChangesAsync();
            return causeOrganogram;
        }

        public async Task<bool> DeleteCauseOrganogramAsync(CauseOrganogram causeOrganogram)
        { 
            causeOrganogram.DeletedAt = DateTime.UtcNow;
            causeOrganogram.DeletedBy = int.Parse(_loggedInUserService.UserId);
            causeOrganogram.IsDeleted = true;
            _applicationDbContext.CauseOrganograms.Update(causeOrganogram);
            return await _applicationDbContext.SaveChangesAsync()>0;  
        }
    }
}
