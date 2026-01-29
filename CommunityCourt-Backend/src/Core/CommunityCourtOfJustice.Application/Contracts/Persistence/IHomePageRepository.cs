using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IHomePageRepository
    {
        Task<IEnumerable<Banner>> GetAllBannersAsync(GetAllBannersQuery request);
        Task<Banner> AddBannerAsync(Banner banner);
        Task<Banner> UpdateBannerAsync(Banner banner);
        Task<Banner> GetBannerByIdAsync(int bannerId);
        Task<bool> DeletedBannerAsync(Banner banner);
        Task<IEnumerable<WelcomeContent>> GetAllWelcomeContentAsync();

    }
}
