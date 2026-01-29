using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetVacancyById
{
    public class GetVacancyByIdQueryHandler : IRequestHandler<GetVacancyByIdQuery, VacancyDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetVacancyByIdQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<VacancyDto> Handle(GetVacancyByIdQuery request, CancellationToken cancellationToken)
        {
            var getVacancy = await _footerRepository.GetVacancyById(request.vacancyId);
            if (getVacancy == null)
            {
                throw new Exception("not found");
            }
            var result = _mapper.Map<VacancyDto>(getVacancy);
            return result;
        }
    }
}
