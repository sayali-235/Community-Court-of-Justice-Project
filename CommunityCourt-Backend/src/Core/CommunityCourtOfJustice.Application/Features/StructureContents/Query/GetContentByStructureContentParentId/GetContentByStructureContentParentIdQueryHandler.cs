using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetContentByStructureContentParentId
{
    public class GetContentByStructureContentParentIdQueryHandler : IRequestHandler<GetContentByStructureContentParentIdQuery, IEnumerable<GetContentByStrucutreContentParentIdDto>>
    {
        private readonly IStructureContentRepository _structureContentRepository;
        private readonly IMapper _mapper;
        public GetContentByStructureContentParentIdQueryHandler(IStructureContentRepository structureContentRepository,IMapper mapper)
        {
            _mapper = mapper;
            _structureContentRepository = structureContentRepository;
        }

        public async  Task<IEnumerable<GetContentByStrucutreContentParentIdDto>> Handle(GetContentByStructureContentParentIdQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _structureContentRepository.GetContentByStructureContentParentId(request.strucutureContentParentId);
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var contents = _mapper.Map<IEnumerable<GetContentByStrucutreContentParentIdDto>>(allContent);
            return contents;
        }

        
    }
}
