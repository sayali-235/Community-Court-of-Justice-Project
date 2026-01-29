using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.AddAboutUsContent;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.AddBanner
{
    public class AddBannerCommandHandler : IRequestHandler<AddBannerCommand, AddBannerDto>
    {
        readonly IHomePageRepository _homePageRepository;
        readonly IMapper _mapper;

        public AddBannerCommandHandler(IHomePageRepository homePageRepository,IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        } 
        
        public async Task<AddBannerDto> Handle(AddBannerCommand request, CancellationToken cancellationToken)
        {
            var result = new Banner();
            _mapper.Map(request.addBannerDto, result);
            var addedBanner = await _homePageRepository.AddBannerAsync(result);
            return request.addBannerDto;
        }
    }
}
