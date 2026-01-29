using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.DeleteContactInfo
{
    public record DeleteContactInfoCommand(int contactInfoId) : IRequest<bool>;
}
