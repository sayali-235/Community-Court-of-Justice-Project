using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.AddNoticeRegistration
{
    public record AddNoticeRegistrationCommand(AddNoticeOfRegistrationDto addNoticeOfRegistrationDto) : IRequest<AddNoticeOfRegistrationDto>;
}
