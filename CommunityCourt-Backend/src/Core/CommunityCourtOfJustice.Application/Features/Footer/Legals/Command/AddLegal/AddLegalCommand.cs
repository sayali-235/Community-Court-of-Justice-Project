using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.AddLegal
{
    public record AddLegalCommand(LegalDto legalDto) : IRequest<LegalDto>;
}
