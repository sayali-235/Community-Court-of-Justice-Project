using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.DeleteMultimedia;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command.DeletePublication
{
    public class DeletePublicationCommandHandler : IRequestHandler<DeletePublicationCommand, bool>
    {
        readonly IMapper _mapper;
        readonly IMultimediaRepository _multimediaRepository;
        public DeletePublicationCommandHandler(IMapper mapper, IMultimediaRepository multimediaRepository)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<bool> Handle(DeletePublicationCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _multimediaRepository.GetPublicationByIdAsync(request.publicationId);
            if (getContent != null)
            {
                var result = await _multimediaRepository.DeletePublicationAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
