using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class HomePageRepository:IHomePageRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public HomePageRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<Banner> AddBannerAsync(Banner banner)
        {
            banner.CreatedAt= DateTime.Now;
            banner.CreatedBy=int.Parse(_loggedInUserService.UserId);
          await _applicationDbContext.Banners.AddAsync(banner);
            await _applicationDbContext.SaveChangesAsync();
            return banner;
        }

        public async Task<bool> DeletedBannerAsync(Banner banner)
        {
            banner.DeletedAt = DateTime.Now;
            banner.DeletedBy=int.Parse(_loggedInUserService.UserId);
            banner.IsDeleted = true;
            _applicationDbContext.Banners.Update(banner);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Banner>> GetAllBannersAsync(GetAllBannersQuery request)
        { 
            var result=_applicationDbContext.Banners.Where(c=>c.IsDeleted==false).AsQueryable();
            var query= DynamicSearchHelper.ApplyDynamicFilters<Banner,GetAllBannersQuery>(result, request);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<WelcomeContent>> GetAllWelcomeContentAsync()
        {

             return await _applicationDbContext.WelcomeContents.Where(c=>c.IsDeleted== false).ToListAsync();
        }

        public async Task<Banner> GetBannerByIdAsync(int bannerId)
        {
            var content=await _applicationDbContext.Banners.FindAsync(bannerId);
            return content; 
        }

        public async Task<Banner> UpdateBannerAsync(Banner banner)
        {
            banner.UpdatedAt = DateTime.Now;
            banner.UpdatedBy= int.Parse(_loggedInUserService.UserId) ;
            _applicationDbContext.Banners.Update(banner);
            await _applicationDbContext.SaveChangesAsync();
            return banner; 
        }

    }
}
