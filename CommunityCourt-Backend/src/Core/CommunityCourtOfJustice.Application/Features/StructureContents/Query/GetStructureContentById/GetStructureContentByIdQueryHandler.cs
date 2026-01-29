using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetStructureContentById
{
    public class GetStructureContentByIdQueryHandler : IRequestHandler<GetStructureContentByIdQuery, GetAllStructureContentDto>
    {
        readonly IMapper _mapper;
        readonly IStructureContentRepository _structureContentRepository;
        public GetStructureContentByIdQueryHandler(IMapper mapper, IStructureContentRepository structureContentRepository)
        {
            _mapper = mapper;
            _structureContentRepository = structureContentRepository;            
        }
        public async Task<GetAllStructureContentDto> Handle(GetStructureContentByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _structureContentRepository.GetStructureContentByIdAsync(request.structureContentId);
            if(content == null)
            {
                throw new Exception("Structure Content Not found");
            }
            var getContents = _mapper.Map<GetAllStructureContentDto>(content);
            return getContents; 
        }
    }
}
