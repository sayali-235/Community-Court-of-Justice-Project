using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.UpdateMultimedia
{
    public class UpdateMultimediaCommandHandler : IRequestHandler<UpdateMultimediaCommand, UpdateMultimediaDto>
    {
        readonly IMapper _mapper;
        readonly IMultimediaRepository _multimediaRepository;
        public UpdateMultimediaCommandHandler(IMultimediaRepository multimediaRepository, IMapper mapper)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<UpdateMultimediaDto> Handle(UpdateMultimediaCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _multimediaRepository.GetMultimediumByIdAsync(request.multimediumId);
            if (updatedContent == null || updatedContent.IsDeleted== true)
            {
                throw new Exception("Multimedia not found");
            }
            _mapper.Map(request.updateMultimediumDto, updatedContent);
            var result = await _multimediaRepository.UpdateMultimediumAsync(updatedContent);
            return request.updateMultimediumDto; 
        }
    }
}
