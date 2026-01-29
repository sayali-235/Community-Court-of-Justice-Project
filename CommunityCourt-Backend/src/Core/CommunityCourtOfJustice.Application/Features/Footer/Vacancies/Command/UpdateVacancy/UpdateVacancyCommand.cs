using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.UpdateVacancy
{
    public record UpdateVacancyCommand(int vacancyId,UpdateVacancyDto updateVacancyDto) : IRequest<UpdateVacancyDto>;
}
