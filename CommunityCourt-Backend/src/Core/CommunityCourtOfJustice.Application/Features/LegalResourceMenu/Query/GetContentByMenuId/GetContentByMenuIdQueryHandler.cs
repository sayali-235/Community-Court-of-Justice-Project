using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId
{
    public class GetContentByMenuIdQueryHandler : IRequestHandler<GetContentByMenuIdQuery, IEnumerable<LegalResourceDto>>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        public GetContentByMenuIdQueryHandler(IMapper mapper, ILegalResourcesRepository legalResourcesRepository)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<LegalResourceDto>> Handle(GetContentByMenuIdQuery request, CancellationToken cancellationToken)
        {
            
            var content = await _legalResourcesRepository.GetContentByMenuIdAsync(request.menuId,request);
            if (content == null)
            {
                throw new Exception("Content us not found");
            }
            var getContents=_mapper.Map<IEnumerable<LegalResourceDto>>(content);
            return getContents; 
        }
    }
}
