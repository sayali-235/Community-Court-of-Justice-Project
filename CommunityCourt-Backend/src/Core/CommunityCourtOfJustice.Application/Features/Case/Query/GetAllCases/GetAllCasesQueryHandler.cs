using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases
{
    public class GetAllCasesQueryHandler : IRequestHandler<GetAllCasesQuery, IEnumerable<CaseWithIdDto>>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;

        public GetAllCasesQueryHandler(ICaseRepository caseRepository, IMapper mapper)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
        }

        //public async Task<IEnumerable<CaseWithIdDto>> Handle(GetAllCasesQuery request, CancellationToken cancellationToken)
        //{
        //    var allCases = await _caseRepository.GetAllCasesAsync();

        //    if (allCases == null)
        //    {
        //        throw new Exception("No cases found.");
        //    }

        //    var caseDtos = _mapper.Map<IEnumerable<CaseWithIdDto>>(allCases);

        //    return caseDtos;
        //}

        public async Task<IEnumerable<CaseWithIdDto>> Handle(GetAllCasesQuery request, CancellationToken cancellationToken)
        {
            var filteredCases = await _caseRepository.GetAllCasesAsync(request, cancellationToken);

            if (filteredCases == null || !filteredCases.Any())
            {
                throw new Exception("No cases found.");
            }

            var caseDtos = _mapper.Map<IEnumerable<CaseWithIdDto>>(filteredCases);

            return caseDtos;
        }

    }
}
