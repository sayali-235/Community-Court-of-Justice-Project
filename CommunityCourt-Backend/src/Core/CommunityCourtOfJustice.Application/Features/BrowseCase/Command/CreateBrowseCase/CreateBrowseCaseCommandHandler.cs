using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Command.CreateBrowseCase
{
    public class CreateBrowseCaseCommandHandler: IRequestHandler<CreateBrowseCaseCommand, BrowseCaseDto>
    {
        private readonly IBrowseCaseRepository _browseCaseRepository;
        private readonly IMapper _mapper;

        public CreateBrowseCaseCommandHandler(IBrowseCaseRepository browseCaseRepository, IMapper mapper)
        {
            _browseCaseRepository = browseCaseRepository;
            _mapper = mapper;
        }

        public async Task<BrowseCaseDto> Handle(CreateBrowseCaseCommand request, CancellationToken cancellationToken)
        {
            // Map the incoming BrowseCaseDto to a BrowseCase entity
            var browseCase = _mapper.Map<Domain.Entities.BrowseCase>(request.browseCaseDto);

            // Save the new BrowseCase entity to the repository
            await _browseCaseRepository.CreateBrowseCaseAsync(browseCase);

            // Map the created BrowseCase entity back to BrowseCaseDto for return
            return _mapper.Map<BrowseCaseDto>(browseCase);
        }
    }
}
