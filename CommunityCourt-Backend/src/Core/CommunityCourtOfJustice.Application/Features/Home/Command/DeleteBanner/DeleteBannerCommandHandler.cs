using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.DeleteBanner
{
    public class DeleteBannerCommandHandler : IRequestHandler<DeleteBannerCommand, bool>
    {
        readonly IHomePageRepository _homePageRepository;
        readonly IMapper _mapper;
        public DeleteBannerCommandHandler(IHomePageRepository homePageRepository,IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _homePageRepository.GetBannerByIdAsync(request.bannerId);
            if(getContent != null)
            {
                var result = await _homePageRepository.DeletedBannerAsync(getContent);
                return result;
            }
            return false;
            
        }
    }
}
