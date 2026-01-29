using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetAllLegalResources;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByPageType;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class LegalResourceRepository : ILegalResourcesRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public LegalResourceRepository(ApplicationDbContext applicationDbContext , ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;         
        }
        public async Task<LegalResource> AddLegalResourceAsync(LegalResource legalResource)
        { 
            legalResource.CreatedAt = DateTime.Now;
            legalResource.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.LegalResources.AddAsync(legalResource);
            await _applicationDbContext.SaveChangesAsync();
            return legalResource;
        }

        public async Task<bool> DeleteLegalResourceAsync(LegalResource legalResource)
        { 
            legalResource.DeletedBy= int.Parse(_loggedInUserService.UserId);
            legalResource.DeletedAt = DateTime.Now;
            legalResource.IsDeleted = true;
            _applicationDbContext.LegalResources.Update(legalResource);
            await _applicationDbContext.SaveChangesAsync();
            return true;

           

        }

        public async Task<IEnumerable<LegalResource>> GetAllLegalResourceAsync(GetAllLegalResourceQuery request)
        { 
            var result = _applicationDbContext.LegalResources.Include(x=>x.Language).Where(c => c.IsDeleted == false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<LegalResource, GetAllLegalResourceQuery>(result, request);
            return await query.ToListAsync();
        }


        public async Task<LegalResource> GetLegalResourceByIdAsync(int legalResourceid)
        { 
            var content =await _applicationDbContext.LegalResources.FindAsync(legalResourceid);
            return content;
        }

        public async Task<LegalResource> UpdateLegalResourceAsync(LegalResource legalResource)
        { 
            legalResource.UpdatedBy=int.Parse(_loggedInUserService.UserId);
            legalResource.UpdatedAt= DateTime.Now;
            _applicationDbContext.LegalResources.Update(legalResource);
            await _applicationDbContext.SaveChangesAsync();
            return legalResource;
        }
        public async Task<IEnumerable<LegalResource>> GetContentByMenuIdAsync(int menuId, GetContentByMenuIdQuery request)
        { 
            var baseQuery=  _applicationDbContext.LegalResources.Include(x=>x.Language).Where(c=>c.MenuId==menuId && c.IsDeleted==false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<LegalResource, GetContentByMenuIdQuery>(baseQuery, request);
            return await query.ToListAsync(); 
        }

        public async Task<IEnumerable<LegalResource>> GetContentByPageTypeAsync(string pageType, GetContentByPageTypeQuery request)
        { 
            var baseQuery = _applicationDbContext.LegalResources.Include(x => x.Language).Where(c => c.PageType == pageType && c.IsDeleted == false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<LegalResource, GetContentByPageTypeQuery>(baseQuery, request);
            return await query.ToListAsync();
        }
    }
}
