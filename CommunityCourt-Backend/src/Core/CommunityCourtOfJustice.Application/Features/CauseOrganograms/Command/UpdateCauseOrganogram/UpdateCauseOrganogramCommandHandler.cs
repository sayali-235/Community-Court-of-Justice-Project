using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.UpdateCauseOrganogram
{
    public class UpdateCauseOrganogramCommandHandler : IRequestHandler<UpdateCauseOrganogramCommand, UpdateCauseOrganogramDto>
    {
        private readonly IMapper _mapper;
        private readonly ICauseOrganogramRepository _causeOrganogramRepository;
        public UpdateCauseOrganogramCommandHandler(IMapper mapper,ICauseOrganogramRepository causeOrganogramRepository)
        {
            _causeOrganogramRepository = causeOrganogramRepository;
            _mapper = mapper;
        }
        public async Task<UpdateCauseOrganogramDto> Handle(UpdateCauseOrganogramCommand request, CancellationToken cancellationToken)
        { 
            var updatedContent = await _causeOrganogramRepository.GetCauseOrganogramByIdAsync(request.causeOrganogramId);
            if (updatedContent == null)
            {
                throw new Exception("content not found");
            }
            _mapper.Map(request.updateCauseOrganogramDto, updatedContent);
            var result = await _causeOrganogramRepository.UpdateCauseOrganogramAsync(updatedContent);
            return request.updateCauseOrganogramDto;
        }
    }
}
