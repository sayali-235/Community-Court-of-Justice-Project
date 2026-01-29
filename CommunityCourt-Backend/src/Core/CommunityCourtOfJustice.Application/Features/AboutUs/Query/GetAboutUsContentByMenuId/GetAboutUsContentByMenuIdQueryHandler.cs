using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentByMenuId
{
    public class GetAboutUsContentByMenuIdQueryHandler : IRequestHandler<GetAboutUsContentByMenuIdQuery, IEnumerable<AboutUsDto>>
    {
        private readonly IAboutUsRepository _aboutRepository;
        private readonly IMapper _mapper;

        public GetAboutUsContentByMenuIdQueryHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AboutUsDto>> Handle(GetAboutUsContentByMenuIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _aboutRepository.GetContentByMenuIdAsync(request.menuId,request);
            
            if (content == null|| !content.Any())
            {
                return Enumerable.Empty<AboutUsDto>();
            }

            var sectionId = content.First().AboutUsSectionId;

            // Pass filtering options to the section query
            var sectionRequest = new GetAboutUsContentBySectionIdQuery(sectionId)
            {
                Title = request.Title, // Or any relevant filters
                LanguageId = request.LanguageId,
                SortBy = request.SortBy,
                SortDirection = request.SortDirection
            };

            var sectionContents = await _aboutRepository.GetAboutUsContentBySectionIdAsync(sectionId, sectionRequest);

            if (sectionContents == null || !sectionContents.Any())
            {
                return Enumerable.Empty<AboutUsDto>();
            }
            var getContents = _mapper.Map<IEnumerable<AboutUsDto>>(sectionContents);
            return getContents;
        }



    }
}
