using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetTenderById
{
    public record GetTenderByIdQuery(int tenderId) : IRequest<TendersDto>;
}
