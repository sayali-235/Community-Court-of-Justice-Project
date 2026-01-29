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

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetLegalResourceById
{
    public class GetLegalResourceByIdQueryHandler : IRequestHandler<GetLegalResourceByIdQuery, LegalResourceDto>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        public GetLegalResourceByIdQueryHandler(IMapper mapper, ILegalResourcesRepository legalResourcesRepository)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mapper = mapper;
        }
        public async Task<LegalResourceDto> Handle(GetLegalResourceByIdQuery request, CancellationToken cancellationToken)
        { 
            var content = await _legalResourcesRepository.GetLegalResourceByIdAsync(request.legalResourceId);
            if (content == null)
            {
                throw new Exception("content not found");
            }
            var getContents=_mapper.Map<LegalResourceDto>(content);
            return getContents;
        }
    }
}
