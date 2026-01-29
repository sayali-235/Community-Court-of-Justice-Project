using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.DeleteNoticeRegistration
{
    public record DeleteNoticeRegistrationCommand(int noticeRegistrationId) : IRequest<bool>;
}
