using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners
{
    public record GetAllBannersQuery: IRequest<IEnumerable<GetBannerDto>>
    {
        public string? BannerText { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
    }
   
}
