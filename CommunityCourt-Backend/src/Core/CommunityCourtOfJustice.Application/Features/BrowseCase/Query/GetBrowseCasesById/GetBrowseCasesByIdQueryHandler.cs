using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesById
{
    public class GetBrowseCasesByIdQueryHandler : IRequestHandler<GetBrowseCasesByIdQuery, BrowseCaseDto>
    {
        private readonly IBrowseCaseRepository _browseCaseRepository;
        private readonly IMapper _mapper;

        public GetBrowseCasesByIdQueryHandler(IBrowseCaseRepository browseCaseRepository, IMapper mapper)
        {
            _browseCaseRepository = browseCaseRepository;
            _mapper = mapper;
        }

        public async Task<BrowseCaseDto> Handle(GetBrowseCasesByIdQuery request, CancellationToken cancellationToken)
        {
            var browseCase = await _browseCaseRepository.GetCaseByIdAsync(request.Id);

            if (browseCase == null)
                return null!; // You can replace with a custom NotFoundException if preferred

            return _mapper.Map<BrowseCaseDto>(browseCase);
        }
    }
}
