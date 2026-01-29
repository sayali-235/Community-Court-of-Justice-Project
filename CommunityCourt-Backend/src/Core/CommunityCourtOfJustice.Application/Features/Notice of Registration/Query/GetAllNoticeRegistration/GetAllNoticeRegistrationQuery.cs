using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration
{
    public record GetAllNoticeRegistrationQuery() : IRequest<IEnumerable<NoticeOfRegistrationDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
