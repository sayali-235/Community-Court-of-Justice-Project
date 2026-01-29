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

namespace CommunityCourtOfJustice.Application.Features.Case.Command.UpdateCase
{
    public class UpdateCaseCommandHandler : IRequestHandler<UpdateCaseCommand, CaseDto>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;
        private readonly FileService _fileService;

        public UpdateCaseCommandHandler(ICaseRepository caseRepository, IMapper mapper,FileService fileService)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
            _fileService = fileService;
        }

        

        public async Task<CaseDto> Handle(UpdateCaseCommand request, CancellationToken cancellationToken)
        {
            var existingCase = await _caseRepository.GetCaseByIdAsync(request.id);

            if (existingCase == null || existingCase.IsDeleted)
            {
                throw new Exception("Not Found");
            }

            _mapper.Map(request.caseDto, existingCase);
            existingCase.CreatedBy = existingCase.CreatedBy;

            if (request.caseDto.Document != null)
            {
                string oldFileName = existingCase.DocumentPath != null ? Path.GetFileName(existingCase.DocumentPath) : null;
                string newPath = await _fileService.UpdateAsync(request.caseDto.Document, oldFileName);
                existingCase.DocumentPath = newPath;
            }

            var updatedCase = await _caseRepository.UpdateAsync(existingCase);

            return _mapper.Map<CaseDto>(updatedCase);
        }

    }
}
