using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetAllLegalResources
{
    public class GetAllLegalResourceQueryHandler : IRequestHandler<GetAllLegalResourceQuery, IEnumerable<LegalResourceDto>>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        public GetAllLegalResourceQueryHandler(IMapper mapper, ILegalResourcesRepository legalResourcesRepository)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<LegalResourceDto>> Handle(GetAllLegalResourceQuery request, CancellationToken cancellationToken)
        { 
            var allContent = await _legalResourcesRepository.GetAllLegalResourceAsync(request);
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var content = _mapper.Map<IEnumerable<LegalResourceDto>>(allContent);
            return content;
        }
    }
}
