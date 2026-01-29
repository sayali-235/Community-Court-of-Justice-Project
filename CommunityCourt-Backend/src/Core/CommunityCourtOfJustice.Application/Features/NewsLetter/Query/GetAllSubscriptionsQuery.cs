using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Query
{
    public record GetAllSubscriptionsQuery : IRequest<IEnumerable<NewsLetterDto>>
    {
        public string? Name { get; set; } 

        public string? Email { get; set; }
        public string? SortBy { get; set; } 
        public string? SortDirection { get; set; } 
    }

}
