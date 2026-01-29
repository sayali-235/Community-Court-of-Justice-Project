using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Command.UpdateEvent
{
    public record UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, UpdateEventDto>
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        private readonly FileService _fileService;
        public UpdateEventCommandHandler(IEventRepository eventRepository,IMapper mapper, FileService fileService)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<UpdateEventDto> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
        {
            //var updateContent = await _eventRepository.GetEventByIdAsync(request.eventId);
            //if (updateContent == null)
            //{
            //    throw new Exception("Content Not Found");
            //}
            //_mapper.Map(request.updateEventDto, updateContent);
            //var result = await _eventRepository.UpdateEventAsync(updateContent);
            //return request.updateEventDto;

            var updateContent = await _eventRepository.GetEventByIdAsync(request.eventId);
            if (updateContent == null)
                throw new Exception("Event not found.");

            _mapper.Map(request.updateEventDto, updateContent);
            // File update logic
            //if (request.updateEventDto.File != null)
            //{
            //    // Extract filename from existing FileUrl (if any)
            //    var existingFileName = updateContent.FileUrl != null
            //        ? Path.GetFileName(updateContent.FileUrl)
            //        : null;

            //    // Upload new file and remove old one if necessary
            //    string newFilePath;

            //    if (!string.IsNullOrEmpty(existingFileName))
            //    {
            //        newFilePath = await _fileService.UpdateAsync(request.updateEventDto.File, existingFileName);
            //    }
            //    else
            //    {
            //        newFilePath = await _fileService.UploadAsync(request.updateEventDto.File);
            //    }

            //    // Update FileUrl
            //    updateContent.FileUrl = newFilePath;
            //}

            // File handling logic (run after mapping)
            if (request.updateEventDto.File != null)
            {
                var existingFileName = updateContent.FileUrl != null
                    ? Path.GetFileName(updateContent.FileUrl)
                    : null;

                var newFilePath = !string.IsNullOrEmpty(existingFileName)
                    ? await _fileService.UpdateAsync(request.updateEventDto.File, existingFileName)
                    : await _fileService.UploadAsync(request.updateEventDto.File);

                updateContent.FileUrl = newFilePath;
            }

            // Map other updated fields
            //_mapper.Map(request.updateEventDto, updateContent);

            await _eventRepository.UpdateEventAsync(updateContent);

            return request.updateEventDto;
        }
    }
}
