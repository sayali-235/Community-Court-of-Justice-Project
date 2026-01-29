using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.AddCauseOrganogram
{
    public class AddCauseOrganogramCommandHandler : IRequestHandler<AddCauseOrganogramCommand, AddCauseOrganogramDto>
    {
        readonly IMapper _mapper;
        readonly ICauseOrganogramRepository _causeOrganogramRepository;
        public AddCauseOrganogramCommandHandler(IMapper mapper, ICauseOrganogramRepository causeOrganogramRepository)
        {
            _causeOrganogramRepository = causeOrganogramRepository;
            _mapper = mapper;
        }
        public async Task<AddCauseOrganogramDto> Handle(AddCauseOrganogramCommand request, CancellationToken cancellationToken)
        { 
            var content = _mapper.Map<CauseOrganogram>(request.addCauseOrganogramDto); 
            var addedContent = await _causeOrganogramRepository.AddCauseOrganogramAsync(content, request.addCauseOrganogramDto.TypeOfPage); 
            var result = _mapper.Map<AddCauseOrganogramDto>(addedContent); 
            return result;
        }

    }
}
