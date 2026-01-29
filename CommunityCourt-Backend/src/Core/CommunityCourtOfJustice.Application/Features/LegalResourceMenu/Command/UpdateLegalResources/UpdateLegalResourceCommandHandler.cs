using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.UpdateLegalResources
{
    public class UpdateLegalResourceCommandHandler : IRequestHandler<UpdateLegalResourceCommand, UpdateLegalResourceDto>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;
        readonly FileService _fileService;
        public UpdateLegalResourceCommandHandler(IMapper mapper, ILegalResourcesRepository legalResourcesRepository, FileService fileService)
        {

            _mapper = mapper;
            _legalResourcesRepository = legalResourcesRepository;
            _fileService = fileService;
        }
        public async Task<UpdateLegalResourceDto> Handle(UpdateLegalResourceCommand request, CancellationToken cancellationToken)
        { 
            var updatedContent = await _legalResourcesRepository.GetLegalResourceByIdAsync(request.legalResourceId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("content not found");
            }
            if (request.updateLegalResourceDto.File != null)
            {
                var filepath = await this._fileService.UpdateAsync(request.updateLegalResourceDto.File, updatedContent.FileUrl);
                request.updateLegalResourceDto.FileUrl = filepath;
            }
            _mapper.Map(request.updateLegalResourceDto, updatedContent);
            var result = await _legalResourcesRepository.UpdateLegalResourceAsync(updatedContent);
            return request.updateLegalResourceDto;
        }
    }
}
