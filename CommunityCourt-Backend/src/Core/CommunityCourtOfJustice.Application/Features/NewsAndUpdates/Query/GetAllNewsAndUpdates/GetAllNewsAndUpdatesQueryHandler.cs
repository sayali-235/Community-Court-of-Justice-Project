using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetAllNewsAndUpdates
{
    public class GetAllNewsAndUpdatesQueryHandler : IRequestHandler<GetAllNewsAndUpdatesQuery, IEnumerable<NewsAndUpdatesDto>>
    {
        private readonly INewsAndUpdatesRepository _newsAndUpdatesRepository;
        private readonly IMapper _mapper;

        public GetAllNewsAndUpdatesQueryHandler(INewsAndUpdatesRepository newsAndUpdatesRepository, IMapper mapper)
        {
            _newsAndUpdatesRepository = newsAndUpdatesRepository;
            _mapper = mapper;
        }

        //public async Task<IEnumerable<NewsAndUpdatesDto>> Handle(GetAllNewsAndUpdatesQuery request, CancellationToken cancellationToken)
        //{
        //    var newsItems = await _newsAndUpdatesRepository.GetLatestNewsAsync(1000, cancellationToken); // Adjust the count as needed

        //    // Use AutoMapper to map entities to DTOs
        //    var newsItemsDto = _mapper.Map<IEnumerable<NewsAndUpdatesDto>>(newsItems);

        //    return newsItemsDto;
        //}

        public async Task<IEnumerable<NewsAndUpdatesDto>> Handle(GetAllNewsAndUpdatesQuery request, CancellationToken cancellationToken)
        {
            var newsItems = await _newsAndUpdatesRepository.GetLatestNewsAsync(request, cancellationToken);

            // Use AutoMapper to map entities to DTOs
            var newsItemsDto = _mapper.Map<IEnumerable<NewsAndUpdatesDto>>(newsItems);

            return newsItemsDto;
        }

    }
}
