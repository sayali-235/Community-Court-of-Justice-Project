using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetLatestNewsById
{
    public class GetLatestNewsByIdQueryHandler : IRequestHandler<GetLatestNewsByIdQuery,NewsAndUpdatesDto>
    {
        private readonly INewsAndUpdatesRepository _newsAndUpdatesRepository;
        private readonly IMapper _mapper;

        public GetLatestNewsByIdQueryHandler(INewsAndUpdatesRepository newsAndUpdatesRepository, IMapper mapper)
        {
            _newsAndUpdatesRepository = newsAndUpdatesRepository;
            _mapper = mapper;
        }

        public async Task<NewsAndUpdatesDto> Handle(GetLatestNewsByIdQuery request, CancellationToken cancellationToken)
        {
            var newsItem = await _newsAndUpdatesRepository.GetDtoByIdAsync(request.Id, cancellationToken);

            //if (newsItem == null)
            //{
            //    throw new KeyNotFoundException("News item not found.");
            //}

            // Use AutoMapper to map the entity to the DTO
            var newsItemDto = _mapper.Map<NewsAndUpdatesDto>(newsItem);
            return newsItemDto;
        }
    }
}
