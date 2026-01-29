using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.AddLegalResources
{
    public class AddLegalResourceCommandHandler : IRequestHandler<AddLegalResourceCommand, AddLegalResourceDto>
    {
        readonly IMapper _mappper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        public AddLegalResourceCommandHandler(IMapper mapper,ILegalResourcesRepository legalResourcesRepository)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mappper = mapper;
        }
        public async Task<AddLegalResourceDto> Handle(AddLegalResourceCommand request, CancellationToken cancellationToken)
        { 
            var result = new LegalResource();
            _mappper.Map(request.addLegalResourceDto, result);
            var addedResource = await _legalResourcesRepository.AddLegalResourceAsync(result);
            return request.addLegalResourceDto;
        }
    }
}
