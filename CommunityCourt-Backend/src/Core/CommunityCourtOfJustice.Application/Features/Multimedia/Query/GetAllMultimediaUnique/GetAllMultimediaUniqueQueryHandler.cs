using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetAllMultimediaUnique
{
    public class GetAllMultimediaUniqueQueryHandler : IRequestHandler<GetAllMultimediaUniqueQuery,IEnumerable<GetMultimediaDto>>
    {
        readonly IMultimediaRepository _multimediaRepository;
        readonly IMapper _mapper;
        public GetAllMultimediaUniqueQueryHandler(IMultimediaRepository multimediaRepository, IMapper mapper)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<IEnumerable<GetMultimediaDto>> Handle(GetAllMultimediaUniqueQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _multimediaRepository.GetAllMultimediaUniqueAsync(request);
            if (allContent == null)
            {
                throw new Exception("Multimedia Not Found");
            }
            var contents = _mapper.Map<IEnumerable<GetMultimediaDto>>(allContent);
            return contents;
        }
    }
}
