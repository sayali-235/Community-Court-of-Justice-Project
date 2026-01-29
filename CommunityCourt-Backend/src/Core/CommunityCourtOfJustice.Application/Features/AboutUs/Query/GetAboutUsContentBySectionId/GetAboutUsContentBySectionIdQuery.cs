using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId
{
    public record GetAboutUsContentBySectionIdQuery(int sectionId) : IRequest<IEnumerable<AboutUsDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
