using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Command.DeleteCase
{
    public class DeleteCaseCommandHandler : IRequestHandler<DeleteCaseCommand, CaseDto>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;

        public DeleteCaseCommandHandler(ICaseRepository caseRepository, IMapper mapper)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
        }

        public async Task<CaseDto> Handle(DeleteCaseCommand request, CancellationToken cancellationToken)
        {
            var existingCase = await _caseRepository.GetCaseByIdAsync(request.Id);

            if (existingCase == null)
            {
                return null;
            }

            var deleteSuccess = await _caseRepository.DeleteAsync(request.Id);

            if (!deleteSuccess)
            {
                return null;
            }

            return _mapper.Map<CaseDto>(existingCase);
        }
    }
}
