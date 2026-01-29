using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.UpdateTender {
    public class UpdateTenderCommandHandler : IRequestHandler<UpdateTenderCommand, UpdateTendersDto> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        readonly FileService _fileService;

        public UpdateTenderCommandHandler(IFooterRepository footerRepository, IMapper mapper, FileService fileService) {
            _footerRepository = footerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<UpdateTendersDto> Handle(UpdateTenderCommand request, CancellationToken cancellationToken) {
            var getTender = await _footerRepository.GetTenderByIdAsync(request.tenderId);
            if (getTender == null) {
                throw new Exception("not found");
            }

            if (request.updateTendersDto.Image != null) {
                var ImageUrl = "";
                if (getTender.ImageUrl != null) {
                    ImageUrl = await this._fileService.UpdateAsync(request.updateTendersDto.Image, getTender.ImageUrl);
                } else {
                    ImageUrl = await this._fileService.UploadAsync(request.updateTendersDto.Image);
                }
                request.updateTendersDto.ImageUrl = ImageUrl;
            }
            if (request.updateTendersDto.Pdf != null) {
                var PdfUrl = "";
                if (getTender.PdfLink != null) {
                    PdfUrl = await this._fileService.UpdateAsync(request.updateTendersDto.Pdf, getTender.PdfLink);
                } else {
                    PdfUrl = await this._fileService.UploadAsync(request.updateTendersDto.Pdf);
                }
                request.updateTendersDto.PdfLink = PdfUrl;
            }

            _mapper.Map(request.updateTendersDto, getTender);
            await _footerRepository.UpdateTenderAsync(getTender);
            return request.updateTendersDto;
        }
    }
}
