using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetNoticeRegistrationById
{
    public record GetNoticeRegistrationByIdQuery(int noticeRegistrationId) : IRequest<NoticeOfRegistrationDto>;
}
