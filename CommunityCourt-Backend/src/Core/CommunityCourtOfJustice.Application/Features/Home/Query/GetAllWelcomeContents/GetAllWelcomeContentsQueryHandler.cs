using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Query.GetAllWelcomeContents
{
    public class GetAllWelcomeContentsQueryHandler : IRequestHandler<GetAllWelcomeContentsQuery, IEnumerable<GetWelcomeContentDto>>
    {
        private readonly IHomePageRepository _homePageRepository;
        private readonly IMapper _mapper;
        public GetAllWelcomeContentsQueryHandler(IHomePageRepository homePageRepository, IMapper mapper)
        {
            _homePageRepository = homePageRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetWelcomeContentDto>> Handle(GetAllWelcomeContentsQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _homePageRepository.GetAllWelcomeContentAsync() ;

            if (allContent == null)
            {
                throw new Exception("content not Found");
            }
            var contents = _mapper.Map<IEnumerable<GetWelcomeContentDto>>(allContent);
            return contents;
        }
    }
}
