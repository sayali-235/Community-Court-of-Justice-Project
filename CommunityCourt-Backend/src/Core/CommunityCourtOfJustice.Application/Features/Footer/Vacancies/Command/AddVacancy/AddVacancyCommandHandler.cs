using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.AddVacancy {
    public class AddVacancyCommandHandler : IRequestHandler<AddVacancyCommand, VacancyDto> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        readonly FileService _fileService;

        public AddVacancyCommandHandler(IFooterRepository footerRepository, IMapper mapper, FileService fileService) {
            _footerRepository = footerRepository;
            _mapper = mapper;
            _fileService = fileService;
        }
        public async Task<VacancyDto> Handle(AddVacancyCommand request, CancellationToken cancellationToken) {
            if (request.vacancyDto.Image != null) {
                var ImageUrl = await this._fileService.UploadAsync(request.vacancyDto.Image);
                request.vacancyDto.ImageUrl = ImageUrl;
            }

            var vacancy = new Vacancy();
            _mapper.Map(request.vacancyDto, vacancy);
            await _footerRepository.AddVacancy(vacancy);
            return request.vacancyDto;

        }
    }
}
