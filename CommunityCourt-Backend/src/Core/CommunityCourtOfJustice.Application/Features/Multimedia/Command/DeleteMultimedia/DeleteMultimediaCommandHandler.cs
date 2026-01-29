using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.DeleteMultimedia
{
    public class DeleteMultimediaCommandHandler : IRequestHandler<DeleteMultimediaCommand, bool>
    {
        readonly IMapper _mapper;
        readonly IMultimediaRepository _multimediaRepository;
        public DeleteMultimediaCommandHandler(IMapper mapper, IMultimediaRepository multimediaRepository)
        {
            _mapper = mapper;
            _multimediaRepository = multimediaRepository;
        }
        public async Task<bool> Handle(DeleteMultimediaCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _multimediaRepository.GetMultimediumByIdAsync(request.multimediaId);
            if (getContent != null)
            {
                var result = await _multimediaRepository.DeleteMultimediumAsync(getContent);
                return result;
            }
            return false; 
        }
    }
}
