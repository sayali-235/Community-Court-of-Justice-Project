using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Command
{
    public class AddStructureContentCommandHandler:IRequestHandler<AddStructureContentCommand, AddStructureContentDto>
    {
        readonly IMapper _mapper;
        readonly IStructureContentRepository _structureContentRepository;
        public AddStructureContentCommandHandler(IMapper mapper, IStructureContentRepository structureContentRepository)
        {
            _mapper = mapper;
            _structureContentRepository = structureContentRepository;
        }
        public async Task<AddStructureContentDto> Handle(AddStructureContentCommand request, CancellationToken cancellationToken)
        {
            var result = new StructureContent();
            _mapper.Map(request.addStructureContent, result);
            var addedStructureContent = await _structureContentRepository.AddStructureContentAsync(result);
            return request.addStructureContent;
        }
    }
}
