using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetAllVacancy
{
    public record GetAllVacancyQuery() : IRequest<IEnumerable<VacancyDto>>
    {
        public int? VacancyId
        {
            get; set;
        }

        public string? Title { get; set; } = null!;

        public string? Content
        {
            get; set;
        }

        public string? Details
        {
            get; set;
        }

        public string? ImageUrl
        {
            get; set;
        }

        public int? LanguageId
        {
            get; set;
        }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
