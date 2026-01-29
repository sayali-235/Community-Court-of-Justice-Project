using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.AddTender {
    public class AddTenderCommandHandler : IRequestHandler<AddTenderCommand, TendersDto> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        readonly FileService _fileService;

        public AddTenderCommandHandler(IFooterRepository footerRepository, IMapper mapper, FileService fileService) {
            _footerRepository = footerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<TendersDto> Handle(AddTenderCommand request, CancellationToken cancellationToken) {
            if (request.tendersDto.Image != null) {
                var ImageUrl = await this._fileService.UploadAsync(request.tendersDto.Image);
                request.tendersDto.ImageUrl = ImageUrl;
            }

            if (request.tendersDto.Pdf != null) {
                var PdfUrl = await this._fileService.UploadAsync(request.tendersDto.Pdf);
                request.tendersDto.PdfLink = PdfUrl;
            }

            var tender = new Tender();
            _mapper.Map(request.tendersDto, tender);
            await _footerRepository.AddTenderAsync(tender);
            return request.tendersDto;
        }
    }
}
