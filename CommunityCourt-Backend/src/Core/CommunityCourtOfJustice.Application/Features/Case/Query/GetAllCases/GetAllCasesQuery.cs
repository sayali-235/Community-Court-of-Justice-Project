using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases
{
    //public record GetAllCasesQuery : IRequest<IEnumerable<CaseWithIdDto>>;


    public record GetAllCasesQuery : IRequest<IEnumerable<CaseWithIdDto>>
    {
        public string? Title { get; set; }

        public string? Country { get; set; }
        public string? JudgeRapporteur { get; set; }

        public string? NatureOfCase { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    }



}
