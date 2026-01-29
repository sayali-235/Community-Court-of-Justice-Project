using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.AddMultimedia;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command
{
    public class AddPublicationCommandHandler : IRequestHandler<AddPublicationCommand, PublicationDto>
    {
        readonly IMultimediaRepository _multimediaRepository;
        readonly IMapper _mapper;

        public AddPublicationCommandHandler(IMultimediaRepository multimediaRepository, IMapper mapper)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<PublicationDto> Handle(AddPublicationCommand request, CancellationToken cancellationToken)
        {
            var result = new Publication();
            _mapper.Map(request.publicationDto, result);
            var addedMultimedia = await _multimediaRepository.AddPublicationAsync(result);
            return request.publicationDto;
        }
    }
}
