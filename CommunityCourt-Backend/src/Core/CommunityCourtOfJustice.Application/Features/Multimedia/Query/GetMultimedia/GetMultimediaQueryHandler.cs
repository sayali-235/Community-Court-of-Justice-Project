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

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimedia
{
    public class GetMultimediaQueryHandler : IRequestHandler<GetMultimediaQuery, IEnumerable<GetMultimediaDto>>
    {
        readonly IMultimediaRepository _multimediaRepository;
        readonly IMapper _mapper;
        public GetMultimediaQueryHandler(IMultimediaRepository multimediaRepository,IMapper mapper)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<IEnumerable<GetMultimediaDto>> Handle(GetMultimediaQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _multimediaRepository.GetAllMultimediaAsync(request);
            if (allContent == null)
            {
                throw new Exception("Multimedia Not Found");
            }
            var contents=_mapper.Map<IEnumerable<GetMultimediaDto>>(allContent);
            return contents; 
        }
    }
}
