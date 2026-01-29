using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetLegalById
{
    public record GetLegalByIdQuery(int legalId) : IRequest<LegalDto>;
}
