using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Command.DeleteEvent
{
    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, bool>
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        public DeleteEventCommandHandler(IEventRepository eventRepository,IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _eventRepository.GetEventByIdAsync(request.eventId);
            if (getContent != null)
            {
                var result = await _eventRepository.DeleteEventAsync(getContent);
                return result;  
            }
            return false;
        }
    }
}
