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

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetEventById
{
    public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, GetEventByIdDto>
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        public GetEventByIdQueryHandler(IEventRepository eventRepository,IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }
        public async Task<GetEventByIdDto> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
        { 
            var content = await _eventRepository.GetEventByIdAsync(request.eventId);
            if (content == null)
            {
                throw new Exception("Content not found");
            }
            var getContents=_mapper.Map<GetEventByIdDto>(content);
            return getContents;
        }
    }
}
