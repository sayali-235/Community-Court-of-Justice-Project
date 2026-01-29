using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetCauseOrganogramById
{
    public class GetCauseOrganogramByIdQueryHandler : IRequestHandler<GetCauseOrganogramByIdQuery, CauseOrganogramDto>
    {
        private readonly IMapper _mapper;
        private readonly ICauseOrganogramRepository _causeOrganogramRepository;
        public GetCauseOrganogramByIdQueryHandler(IMapper mapper,ICauseOrganogramRepository causeOrganogramRepository)
        {
            _causeOrganogramRepository = causeOrganogramRepository;
            _mapper = mapper;
        }
        public async Task<CauseOrganogramDto> Handle(GetCauseOrganogramByIdQuery request, CancellationToken cancellationToken)
        { 
            var content = await _causeOrganogramRepository.GetCauseOrganogramByIdAsync(request.causeOrganogramId);
            if (content == null)
            {
                throw new Exception("Content not found");
            }
            var getContents=_mapper.Map<CauseOrganogramDto>(content);
            return getContents;
        }
    }
}
