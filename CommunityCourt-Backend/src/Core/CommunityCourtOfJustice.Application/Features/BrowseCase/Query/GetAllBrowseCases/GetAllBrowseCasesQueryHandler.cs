using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetAllBrowseCases
{
    public class GetAllBrowseCasesQueryHandler : IRequestHandler<GetAllBrowseCasesQuery, List<BrowseCaseDto>>
    {
        private readonly IBrowseCaseRepository _browseCaseRepository;
        private readonly IMapper _mapper;

        public GetAllBrowseCasesQueryHandler(IBrowseCaseRepository browseCaseRepository, IMapper mapper)
        {
            _browseCaseRepository = browseCaseRepository;
            _mapper = mapper;
        }

        //public async Task<List<BrowseCaseDto>> Handle(GetAllBrowseCasesQuery request, CancellationToken cancellationToken)
        //{
        //    var browseCases = await _browseCaseRepository.GetAllCasesAsync();
        //    return _mapper.Map<List<BrowseCaseDto>>(browseCases);
        //}


        public async Task<List<BrowseCaseDto>> Handle(GetAllBrowseCasesQuery request, CancellationToken cancellationToken)
        {
            var filteredBrowseCases = await _browseCaseRepository.GetAllCasesAsync(request, cancellationToken);

            if (filteredBrowseCases == null || !filteredBrowseCases.Any())
            {
                throw new Exception("No browse cases found.");
            }

            var browseCaseDtos = _mapper.Map<List<BrowseCaseDto>>(filteredBrowseCases);

            return browseCaseDtos;
        }

    }
}
