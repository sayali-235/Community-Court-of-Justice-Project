using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetAllMultimediaUnique
{
    public record GetAllMultimediaUniqueQuery() : IRequest<IEnumerable<GetMultimediaDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
