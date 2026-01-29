using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.UpdateVacancy {
    public class UpdateVacancyCommandHandler : IRequestHandler<UpdateVacancyCommand, UpdateVacancyDto> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        readonly FileService _fileService;

        public UpdateVacancyCommandHandler(IFooterRepository footerRepository, IMapper mapper, FileService fileService) {
            _footerRepository = footerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<UpdateVacancyDto> Handle(UpdateVacancyCommand request, CancellationToken cancellationToken) {
            var getVacancy = await _footerRepository.GetVacancyById(request.vacancyId);
            if (getVacancy == null) {
                throw new Exception("not found");
            }

            if (request.updateVacancyDto.Image != null) {
                var ImageUrl = "";
                if (getVacancy.ImageUrl != null) {
                    ImageUrl = await this._fileService.UpdateAsync(request.updateVacancyDto.Image, getVacancy.ImageUrl);
                } else {
                    ImageUrl = await this._fileService.UploadAsync(request.updateVacancyDto.Image);
                }
                request.updateVacancyDto.ImageUrl = ImageUrl;
            }

            _mapper.Map(request.updateVacancyDto, getVacancy);
            await _footerRepository.UpdateVacancy(getVacancy);
            return request.updateVacancyDto;
        }
    }
}
