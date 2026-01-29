using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Command.CreateCase
{
    public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, CaseDto>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;
        private readonly FileService _fileService;

        public CreateCaseCommandHandler(
            ICaseRepository caseRepository,
            IMapper mapper, FileService fileService)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<CaseDto> Handle(CreateCaseCommand request, CancellationToken cancellationToken)
        {
            var caseEntity = _mapper.Map<Domain.Entities.Case>(request.caseDto);
            if (request.caseDto.Document != null)
            {
                var UploadPath = await _fileService.UploadAsync(request.caseDto.Document);
                caseEntity.DocumentPath = UploadPath;
            }
            
            caseEntity.CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            
            var createdCase = await _caseRepository.AddAsync(caseEntity);

            
            return _mapper.Map<CaseDto>(createdCase);

        }
    }
}
