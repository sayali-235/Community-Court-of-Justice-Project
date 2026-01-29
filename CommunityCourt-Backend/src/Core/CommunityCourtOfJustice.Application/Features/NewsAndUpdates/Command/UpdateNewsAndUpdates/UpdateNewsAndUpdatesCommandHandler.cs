using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.UpdateNewsAndUpdates
{
    public class UpdateNewsAndUpdatesCommandHandler : IRequestHandler<UpdateNewsAndUpdatesCommand, int>
    {
        private readonly INewsAndUpdatesRepository _newsAndUpdatesRepository;
        private readonly IMapper _mapper;
        //private readonly FileService _fileService;

        public UpdateNewsAndUpdatesCommandHandler(INewsAndUpdatesRepository newsAndUpdatesRepository, IMapper mapper, FileService fileService)
        {
            _newsAndUpdatesRepository = newsAndUpdatesRepository;
            _mapper = mapper;
            //_fileService = fileService;
        }

        public async Task<int> Handle(UpdateNewsAndUpdatesCommand request, CancellationToken cancellationToken)
        {
            var newsItem = await _newsAndUpdatesRepository.GetByIdAsync(request.NewsDto.Id, cancellationToken);
            if (newsItem == null)
            {
                throw new KeyNotFoundException("News item not found.");
            }

            // Use AutoMapper to map DTO to Entity
            _mapper.Map(request.NewsDto, newsItem);

            // Update the entity in the repository
            await _newsAndUpdatesRepository.UpdateAsync(newsItem, cancellationToken);

            return newsItem.Id;


        }
    }
}
