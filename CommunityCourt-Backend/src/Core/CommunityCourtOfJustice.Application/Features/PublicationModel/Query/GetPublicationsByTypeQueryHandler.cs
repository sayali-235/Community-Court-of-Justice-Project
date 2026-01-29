using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Query
{
    public class GetPublicationsByTypeQueryHandler : IRequestHandler<GetPublicationsByTypeQuery, List<GetPublicationDto>>
    {
        private readonly IMultimediaRepository _multimediaRepository;
        private readonly IMapper _mapper;

        public GetPublicationsByTypeQueryHandler(IMultimediaRepository multimediaRepository, IMapper mapper)
        {
            _multimediaRepository = multimediaRepository;
            _mapper = mapper;
        }
        public async Task<List<GetPublicationDto>> Handle(GetPublicationsByTypeQuery request, CancellationToken cancellationToken)
        {
            var pubItems = await _multimediaRepository.GetPublicationsByTypeAsync(request.type,request);
            return _mapper.Map<List<GetPublicationDto>>(pubItems);
        }
    }
}
