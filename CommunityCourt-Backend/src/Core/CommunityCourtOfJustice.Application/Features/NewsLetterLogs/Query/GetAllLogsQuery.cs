using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query
{
    public record GetAllLogsQuery : IRequest<IEnumerable<NewsletterSubscriptionLog>>
    {
        public string? EndUserName { get; set; }
        public string? Email { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    };   
}
