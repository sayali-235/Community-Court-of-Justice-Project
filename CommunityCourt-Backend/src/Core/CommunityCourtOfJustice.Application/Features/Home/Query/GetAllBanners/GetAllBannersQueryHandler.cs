using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners
{
    public class GetAllBannersQueryHandler : IRequestHandler<GetAllBannersQuery, IEnumerable<GetBannerDto>>
    {
        private readonly IHomePageRepository _homePageRepository;
        private readonly IMapper _mapper;
        public GetAllBannersQueryHandler(IHomePageRepository homePageRepository ,IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetBannerDto>> Handle(GetAllBannersQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _homePageRepository.GetAllBannersAsync(request);
             
            if (allContent == null)
            {
                throw new Exception("content not Found");
            }
            var contents = _mapper.Map<IEnumerable<GetBannerDto>>(allContent);
            return contents;
        }
    }
}
