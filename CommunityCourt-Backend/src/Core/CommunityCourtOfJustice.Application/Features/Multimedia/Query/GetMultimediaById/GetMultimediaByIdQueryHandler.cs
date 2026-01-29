using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimediaById
{
    public class GetMultimediaByIdQueryHandler : IRequestHandler<GetMultimediaByIdQuery, GetMultimediaDto>
    {
        readonly IMapper _mappper;
        readonly IMultimediaRepository _multimediaRepository;
        public GetMultimediaByIdQueryHandler(IMapper mapper, IMultimediaRepository multimediaRepository)
        {
            _mappper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<GetMultimediaDto> Handle(GetMultimediaByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _multimediaRepository.GetMultimediumByIdAsync(request.multimediaId);
            if (content == null)
            {
                throw new Exception("Multimedia not found");
            }
            var getContents=_mappper.Map<GetMultimediaDto>(content);
            return getContents; 
        }
    }
}
