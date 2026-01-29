using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Command.AddEvent
{
    public class AddEventCommandHandler : IRequestHandler<AddEventCommand, AddEventDto>
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        private readonly FileService _fileService;
        public AddEventCommandHandler(IEventRepository eventRepository,IMapper mapper, FileService fileService)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<AddEventDto> Handle(AddEventCommand request, CancellationToken cancellationToken)
        {
            

            var eventEntity = _mapper.Map<Event>(request.addeventDto);
             
            if (request.addeventDto.File != null)
            {
                var fileUrl = await _fileService.UploadAsync(request.addeventDto.File);
                eventEntity.FileUrl = fileUrl;
            }


            var addedEvent = await _eventRepository.AddEventAsync(eventEntity);


            return _mapper.Map<AddEventDto>(addedEvent);
        }
    }
}
