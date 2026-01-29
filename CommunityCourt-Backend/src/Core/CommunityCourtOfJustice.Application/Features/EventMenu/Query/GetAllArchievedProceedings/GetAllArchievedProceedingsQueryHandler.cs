using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllArchievedProceedings
{
    public class GetAllArchievedProceedingsQueryHandler : IRequestHandler<GetAllArchievedProceedingsQuery, IEnumerable<GetEventByIdDto>>
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public GetAllArchievedProceedingsQueryHandler(IEventRepository eventRepository, IMapper mapper)
        {
           _eventRepository = eventRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetEventByIdDto>> Handle(GetAllArchievedProceedingsQuery request, CancellationToken cancellationToken)
        {
            var result = await _eventRepository.GetAllArchievedProceedingsAsync();
            return _mapper.Map<IEnumerable<GetEventByIdDto>>(result);
        }
    }
}
