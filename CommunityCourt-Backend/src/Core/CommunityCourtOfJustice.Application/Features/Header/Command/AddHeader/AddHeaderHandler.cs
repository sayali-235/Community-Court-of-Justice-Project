using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Features.Header.Command.AddHeader;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.AddHeader {
    public class AddHeaderHandler : IRequestHandler<AddHeaderCommand, AddHeaderDto> {
        readonly IHeaderRepository _headerRepository;
        readonly IMapper _mapper;
        readonly FileService _fileService;

        public AddHeaderHandler(IHeaderRepository headerRepository, IMapper mapper, FileService fileService) {
            _headerRepository = headerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<AddHeaderDto> Handle(AddHeaderCommand request, CancellationToken cancellationToken) {

            var logoUrl = await this._fileService.UploadAsync(request.addHeaderDto.Logo);

            var result = new CourtInformation() {
                CourtInfo = request.addHeaderDto.CourtInfo,
                LogoPath = logoUrl,
                LanguageId = request.addHeaderDto.LanguageId,
                CreatedBy = request.addHeaderDto.CreatedBy,
                CreatedAt = request.addHeaderDto.CreatedAt,
            };
            //request.addHeaderDto.LogoPath = logoUrl;
            //_mapper.Map(request.addHeaderDto, result);
            var addedContent = await _headerRepository.AddHeaderAsync(result);
            return request.addHeaderDto;
        }
    }
}
