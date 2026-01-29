using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.DeleteVacancy
{
    public record DeleteVacancyCommand(int vacancyId) : IRequest<bool>;
}
