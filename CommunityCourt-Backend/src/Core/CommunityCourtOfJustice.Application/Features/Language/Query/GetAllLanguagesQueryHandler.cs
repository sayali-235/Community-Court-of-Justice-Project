using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Language.Query
{
    public class GetAllLanguagesQueryHandler : IRequestHandler<GetAllLanguagesQuery, IEnumerable<LanguageDto>>
    {
        private readonly ILanguageRepository _languageUsRepository;
        private readonly IMapper _mapper;
        public GetAllLanguagesQueryHandler(ILanguageRepository languageUsRepository, IMapper mapper)
        {
            _languageUsRepository = languageUsRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<LanguageDto>> Handle(GetAllLanguagesQuery request, CancellationToken cancellationToken)
        {
            var getLanguages = await _languageUsRepository.GetAllLanguagesAsync();
            var languages = _mapper.Map<IEnumerable<LanguageDto>>(getLanguages);
            return languages;
        }
    }
}
