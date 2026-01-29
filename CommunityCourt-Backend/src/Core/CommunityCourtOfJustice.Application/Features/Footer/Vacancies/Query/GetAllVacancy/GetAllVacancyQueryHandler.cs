using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetAllVacancy
{
    public class GetAllVacancyQueryHandler : IRequestHandler<GetAllVacancyQuery, IEnumerable<VacancyDto>>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetAllVacancyQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<VacancyDto>> Handle(GetAllVacancyQuery request, CancellationToken cancellationToken)
        {
            var getVacancies = await _footerRepository.GetAllVacancies(request, cancellationToken);
            if (getVacancies == null)
            {
                throw new Exception("not found");
            }
            var vacancies = _mapper.Map<IEnumerable<VacancyDto>>(getVacancies);
            return vacancies;
        }
    }
}
