using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Query.GetCaseById
{
    public class GetCaseByIdQueryHandler : IRequestHandler<GetCaseByIdQuery, CaseWithIdDto>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;

        public GetCaseByIdQueryHandler(ICaseRepository caseRepository, IMapper mapper)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
        }

        public async Task<CaseWithIdDto> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
        {
            var caseEntity = await _caseRepository.GetCaseByIdAsync(request.Id);

            if (caseEntity == null)
            {
                throw new Exception($"Case with Id {request.Id} not found.");
            }

            var caseDto = _mapper.Map<CaseWithIdDto>(caseEntity);

            return caseDto;
        }
    }
}
