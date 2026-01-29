using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Command.UpdateStructureContent
{
    public class UpdateStructureContentCommandHandler : IRequestHandler<UpdateStructureContentCommand, UpdateStructureContentDto>
    {
        readonly IMapper _mapper;
        readonly IStructureContentRepository _structureContentRepository;
        public UpdateStructureContentCommandHandler(IMapper mapper, IStructureContentRepository structureContentRepository)
        {
            _mapper = mapper;   
            _structureContentRepository = structureContentRepository;
        }
        public async Task<UpdateStructureContentDto> Handle(UpdateStructureContentCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _structureContentRepository.GetStructureContentByIdAsync(request.structureId);
            if (updatedContent == null|| updatedContent.IsDeleted == true)
            {
                throw new Exception("Structure content not found");
            }
            _mapper.Map(request.updateStructureContentDto, updatedContent);
            var result = await _structureContentRepository.UpdateStructureContentAsync(updatedContent);
            return request.updateStructureContentDto;
        }
    }
}
