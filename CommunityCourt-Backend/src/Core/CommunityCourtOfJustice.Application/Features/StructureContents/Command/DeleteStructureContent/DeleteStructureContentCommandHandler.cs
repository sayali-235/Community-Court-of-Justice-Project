using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.StructureContents.Command.DeleteStructureContent
{
    public class DeleteStructureContentCommandHandler : IRequestHandler<DeleteStructureContentCommand, bool>
    {
        readonly IMapper _mapper;
        readonly IStructureContentRepository _structureContentRepository;
        public DeleteStructureContentCommandHandler(IMapper mapper, IStructureContentRepository structureContentRepository)
        {
            _mapper = mapper;
            _structureContentRepository = structureContentRepository;
        }
        public async Task<bool> Handle(DeleteStructureContentCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _structureContentRepository.GetStructureContentByIdAsync(request.structureId);
            if (getContent != null)
            {
                var result=await _structureContentRepository.DeleteStructureContentAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
