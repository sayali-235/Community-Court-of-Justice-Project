using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetAllNewsAndUpdates
{
    public class GetAllNewsAndUpdatesQuery : IRequest<IEnumerable<NewsAndUpdatesDto>>
    {
        public string? Title { get; set; } = null!;


        public int? LanguageId { get; set; }


        public DateOnly? UpdatedAt { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    }
}
