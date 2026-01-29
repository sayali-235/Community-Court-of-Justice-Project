using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage
{
    public class GetContentByTypeofPageQueryHandler : IRequestHandler<GetContentByTypeofPageQuery, IEnumerable<CauseOrganogramDto>>
    {
        private readonly IMapper _mapper;
        private readonly ICauseOrganogramRepository _causeOrganogramRepository;
        public GetContentByTypeofPageQueryHandler(IMapper mapper, ICauseOrganogramRepository causeOrganogramRepository)
        {
            _causeOrganogramRepository = causeOrganogramRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CauseOrganogramDto>> Handle(GetContentByTypeofPageQuery request, CancellationToken cancellationToken)
        {
            var allContent =await _causeOrganogramRepository.GetContentByTypeofPageAsync(request.typeofPage,request);
            //if (allContent == null || !allContent.Any())
            //{
            //    throw new Exception("Content not found");
            //}
            var contents = _mapper.Map<IEnumerable<CauseOrganogramDto>>(allContent);
            return contents;  
        }
    }
}
