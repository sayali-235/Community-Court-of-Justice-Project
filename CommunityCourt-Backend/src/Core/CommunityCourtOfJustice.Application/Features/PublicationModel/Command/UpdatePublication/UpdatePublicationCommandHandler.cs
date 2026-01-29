using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.UpdateMultimedia;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command.UpdatePublication
{
    public class UpdatePublicationCommandHandler : IRequestHandler<UpdatePublicationCommand, PublicationDto>
    {
        readonly IMapper _mapper;
        readonly IMultimediaRepository _multimediaRepository;
        public UpdatePublicationCommandHandler(IMultimediaRepository multimediaRepository, IMapper mapper)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<PublicationDto> Handle(UpdatePublicationCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _multimediaRepository.GetPublicationByIdAsync(request.publicationId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("Multimedia not found");
            }
            _mapper.Map(request.publicationDto, updatedContent);
            var result = await _multimediaRepository.UpdatePublicationAsync(updatedContent);
            return request.publicationDto;
        }
    }
}
