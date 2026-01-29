using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByPageType
{
    public class GetContentByPageTypeQueryHandler : IRequestHandler<GetContentByPageTypeQuery, IEnumerable<LegalResourceDto>>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        public GetContentByPageTypeQueryHandler(ILegalResourcesRepository legalResourcesRepository,IMapper mapper)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<LegalResourceDto>> Handle(GetContentByPageTypeQuery request, CancellationToken cancellationToken)
        { 
            var content = await _legalResourcesRepository.GetContentByPageTypeAsync(request.pageType,request);
            if (content == null)
            {
                throw new Exception("Content Not Found");
            }
            var getContents = _mapper.Map<IEnumerable<LegalResourceDto>>(content);
            return getContents;
        }
    }
}
