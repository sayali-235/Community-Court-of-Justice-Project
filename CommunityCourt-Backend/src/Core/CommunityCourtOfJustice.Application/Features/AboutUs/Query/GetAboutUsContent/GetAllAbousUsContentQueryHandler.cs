using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent {
    public class GetAllAbousUsContentQueryHandler : IRequestHandler<GetAllAbousUsContentQuery, IEnumerable<AboutUsDto>> {
        private readonly IAboutUsRepository _aboutUsRepository;
        private readonly IMapper _mapper;
        public GetAllAbousUsContentQueryHandler(IAboutUsRepository aboutUsRepository, IMapper mapper) {
            _aboutUsRepository = aboutUsRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<AboutUsDto>> Handle(GetAllAbousUsContentQuery request, CancellationToken cancellationToken) {
            var allContent = await _aboutUsRepository.GetAllAboutUsContentAsync();

            // Filter out records with IsDeleted == true
            
            var filteredContent = allContent?.Where(c => c.IsDeleted == false).ToList();
            if (filteredContent == null)
            {
                throw new Exception("content not Found");
            }
            var contents = _mapper.Map<IEnumerable<AboutUsDto>>(filteredContent);
            return contents;
        }
    }
}
