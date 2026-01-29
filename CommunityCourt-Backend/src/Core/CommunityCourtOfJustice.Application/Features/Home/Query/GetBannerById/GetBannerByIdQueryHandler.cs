using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Query.GetBannerById
{
    public class GetBannerByIdQueryHandler : IRequestHandler<GetBannerByIdQuery, GetBannerDto>
    {
        readonly IHomePageRepository _homePageRepository;
        readonly IMapper _mapper;
        public GetBannerByIdQueryHandler(IHomePageRepository homePageRepository,IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        }
        public async Task<GetBannerDto> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _homePageRepository.GetBannerByIdAsync(request.bannerId);
            if (content == null)
            {
                throw new Exception("banner not found");
            }
            var getContents=_mapper.Map<GetBannerDto>(content);
            return getContents; 
        }
    }
}
