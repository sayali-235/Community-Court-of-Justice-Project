using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId
{
    public class GetAboutUsContentBySectionIdQueryHandler : IRequestHandler<GetAboutUsContentBySectionIdQuery,IEnumerable<AboutUsDto>>
    {
        private readonly IAboutUsRepository _aboutRepository;
        private readonly IMapper _mapper;

        public GetAboutUsContentBySectionIdQueryHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AboutUsDto>> Handle(GetAboutUsContentBySectionIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _aboutRepository.GetAboutUsContentBySectionIdAsync(request.sectionId,request);
            if (content == null)
            {
                throw new Exception("Content Not Found");
            }
            var getContents = _mapper.Map<IEnumerable<AboutUsDto>>(content);
            return getContents;
        }
    }
}
