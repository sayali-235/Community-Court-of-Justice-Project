using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Features.Header.Command.UpdateHeader;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.UpdateHeader {
    public class UpdateHeaderCommandHandler : IRequestHandler<UpdateHeaderCommand, UpdateHeaderDto> {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;
        readonly FileService _fileService;

        public UpdateHeaderCommandHandler(IHeaderRepository headerRepository, IMapper mapper, FileService fileService) {
            _headerRepository = headerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<UpdateHeaderDto> Handle(UpdateHeaderCommand request, CancellationToken cancellationToken) {
            var updatedContent = await _headerRepository.GetHeaderByIdAsync(request.headerId);
            if (updatedContent == null || updatedContent.IsDeleted == true) {
                throw new Exception("content not present");
            }
            if (request.updateHeaderDto.Logo != null) {
                //var logoUrl = await this._fileService.UploadAsync(request.updateHeaderDto.Logo);
                var logoUrl = await this._fileService.UpdateAsync(request.updateHeaderDto.Logo, updatedContent.LogoPath);
                request.updateHeaderDto.LogoPath = logoUrl;
            }
            _mapper.Map(request.updateHeaderDto, updatedContent);
            var result = await _headerRepository.UpdateHeaderAsync(updatedContent);
            return request.updateHeaderDto;
        }
    }
}
