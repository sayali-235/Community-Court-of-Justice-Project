using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType
{
    public class GetNewsAndUpdatesByTypeQueryHandler : IRequestHandler<GetNewsAndUpdatesByTypeQuery, List<NewsAndUpdatesDto>>
    {
        private readonly INewsAndUpdatesRepository _repository;
        private readonly IMapper _mapper;

        public GetNewsAndUpdatesByTypeQueryHandler(INewsAndUpdatesRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<NewsAndUpdatesDto>> Handle(GetNewsAndUpdatesByTypeQuery request, CancellationToken cancellationToken)
        {
            var newsItems = await _repository.GetNewsByTypeAsync(request.Type);
            return _mapper.Map<List<NewsAndUpdatesDto>>(newsItems);
        }
    }
}
