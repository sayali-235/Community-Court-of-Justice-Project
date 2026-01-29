using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.UpdateNoticeRegistration
{
    public record UpdateNoticeRegistrationCommand(int noticeRegistrationId,UpdateNoticeOfRegistrationDto updateNoticeOfRegistrationDto) : IRequest<UpdateNoticeOfRegistrationDto>;
}
