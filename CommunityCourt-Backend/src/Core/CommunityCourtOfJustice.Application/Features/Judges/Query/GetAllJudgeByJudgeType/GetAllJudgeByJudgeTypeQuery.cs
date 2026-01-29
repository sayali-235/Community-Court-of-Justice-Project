using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType
{
    public record GetAllJudgeByJudgeTypeQuery(string judgeType) : IRequest<IEnumerable<JudgeDto>>
    {
        public int? LanguageId { get; set; }
        public string? Name { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }


}
