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

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetAllStructureContent
{
    public class GetAllStructureContentQueryHandler : IRequestHandler<GetAllStructureContentQuery, IEnumerable<GetAllStructureContentDto>>
    {
        readonly IMapper _mapper;
        readonly IStructureContentRepository _structureContentRepository;
        public GetAllStructureContentQueryHandler(IMapper mapper,IStructureContentRepository structureContentRepository)
        {
            _mapper = mapper;
            _structureContentRepository = structureContentRepository;
        }
        public async Task<IEnumerable<GetAllStructureContentDto>> Handle(GetAllStructureContentQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _structureContentRepository.GetAllStructureContentAsync(request);
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var contents=_mapper.Map<IEnumerable<GetAllStructureContentDto>>(allContent);
            return contents;
             
        }
    }
}
