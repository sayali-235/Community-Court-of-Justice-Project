using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.AddMultimedia
{
    public class AddMultimediaCommandHandler : IRequestHandler<AddMultimediaCommand, AddMultimediaDto>
    {
        readonly IMultimediaRepository _multimediaRepository;
        readonly IMapper _mapper;

        public AddMultimediaCommandHandler(IMultimediaRepository multimediaRepository,IMapper mapper)
        {
           _mapper = mapper;
           _multimediaRepository = multimediaRepository;
        }
        public async Task<AddMultimediaDto> Handle(AddMultimediaCommand request, CancellationToken cancellationToken)
        { 
            var result = new Multimedium();
            _mapper.Map(request.addMultimediaDto, result);
            var addedMultimedia = await _multimediaRepository.AddMultimediaAsync(result);
            return request.addMultimediaDto;
        }
    }
}
