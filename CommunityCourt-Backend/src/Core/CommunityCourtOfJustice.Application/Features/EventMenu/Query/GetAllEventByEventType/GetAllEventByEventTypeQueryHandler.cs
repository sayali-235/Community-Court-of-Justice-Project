using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllEventByEventType {
    public class GetAllEventByEventTypeQueryHandler : IRequestHandler<GetAllEventByEventTypeQuery, IEnumerable<GetAllEventByEventTypeDto>> {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        public GetAllEventByEventTypeQueryHandler(IEventRepository eventRepository, IMapper mapper) {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetAllEventByEventTypeDto>> Handle(GetAllEventByEventTypeQuery request, CancellationToken cancellationToken) {
            if (request.eventType != null || request.eventType != "") {
                var allcontent = await _eventRepository.GetAllEventByEventTypeAsync(request, request.eventType);
                var contents = _mapper.Map<IEnumerable<GetAllEventByEventTypeDto>>(allcontent);
                return contents;
            } else {
                var allcontent = await _eventRepository.GetAllEventByEventTypeAsync(request);
                var contents = _mapper.Map<IEnumerable<GetAllEventByEventTypeDto>>(allcontent);
                return contents;
            }
        }
    }
}
