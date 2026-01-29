using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.AddTender
{
    public record AddTenderCommand(TendersDto tendersDto) : IRequest<TendersDto>;
}
