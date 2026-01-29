using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.UpdateBanner
{
    public class UpdateBannerCommandHandler : IRequestHandler<UpdateBannerCommand, UpdateBannerDto>
    {
        readonly IHomePageRepository _homePageRepository;
        readonly IMapper _mapper;
        public UpdateBannerCommandHandler(IHomePageRepository homePageRepository, IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        }
        public async Task<UpdateBannerDto> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _homePageRepository.GetBannerByIdAsync(request.bannerId);
            if (updatedContent == null|| updatedContent.IsDeleted == true)
            {
                throw new Exception("Banner Not Present");
            } 
            _mapper.Map(request.updateBannerDto, updatedContent);
            var result = await _homePageRepository.UpdateBannerAsync(updatedContent);
            return request.updateBannerDto; 
        }
    }
}
