using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentById
{
    public class GetAboutUsContentByIdQueryHandler : IRequestHandler<GetAboutUsContentByIdQuery, AboutUsDto>
    {
        private readonly IAboutUsRepository _aboutRepository;
        private readonly IMapper _mapper;

        public GetAboutUsContentByIdQueryHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }
        public async Task<AboutUsDto> Handle(GetAboutUsContentByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _aboutRepository.GetAboutUsContentByIdAsync(request.aboutUsContentId);
            if (content == null)
            {
              throw new Exception("event not found");
            }
            var getContents = _mapper.Map<AboutUsDto>(content);
            return getContents;
        }
    }
}
