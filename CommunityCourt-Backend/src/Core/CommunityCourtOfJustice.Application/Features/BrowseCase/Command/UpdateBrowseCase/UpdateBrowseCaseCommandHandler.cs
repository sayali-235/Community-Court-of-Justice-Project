using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Command.UpdateBrowseCase
{
    public class UpdateBrowseCaseCommandHandler: IRequestHandler<UpdateBrowseCaseCommand, BrowseCaseDto>
    {
        private readonly IBrowseCaseRepository _browseCaseRepository;
        private readonly IMapper _mapper;

        public UpdateBrowseCaseCommandHandler(IBrowseCaseRepository browseCaseRepository, IMapper mapper)
        {
            _browseCaseRepository = browseCaseRepository;
            _mapper = mapper;
        }

        public async Task<BrowseCaseDto> Handle(UpdateBrowseCaseCommand request, CancellationToken cancellationToken)
        {
            // Fetch the existing BrowseCase entity from the database
            var browseCase = await _browseCaseRepository.GetCaseByIdAsync(request.BrowseCaseDto.Id);

            if (browseCase == null)
            {
                // Handle case where BrowseCase does not exist (return null or throw an exception)
                throw new Exception("BrowseCase not found.");
            }

            // Map the updated data from BrowseCaseDto to the BrowseCase entity
            _mapper.Map(request.BrowseCaseDto, browseCase);

            // Update the BrowseCase entity in the database
            await _browseCaseRepository.UpdateBrowseCaseAsync(browseCase);

            // Return the updated BrowseCaseDto
            return _mapper.Map<BrowseCaseDto>(browseCase);
        }
    }
}
