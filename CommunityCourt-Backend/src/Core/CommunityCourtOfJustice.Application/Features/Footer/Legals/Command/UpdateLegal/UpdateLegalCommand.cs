using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.UpdateLegal
{
    public record UpdateLegalCommand(int legalId,UpdateLegalDto updateLegalDto) : IRequest<UpdateLegalDto>;
}
