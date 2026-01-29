using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.AddContactInfo
{
    public record AddContactInfoCommand(AddContactInfoDto addContactInfoDto) : IRequest<AddContactInfoDto>;
}
