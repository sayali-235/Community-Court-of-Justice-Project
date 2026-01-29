using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EmailTemp.Query
{
    public record GetAllEmailTemplatesQuery : IRequest<IEnumerable<EmailTemplate>>
    {
        public string? Name { get; set; }
        public string? Subject { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
