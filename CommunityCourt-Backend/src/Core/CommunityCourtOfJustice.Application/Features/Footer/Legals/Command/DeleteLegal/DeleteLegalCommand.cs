using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.DeleteLegal
{
    public record DeleteLegalCommand(int legalId) : IRequest<bool>;
}
