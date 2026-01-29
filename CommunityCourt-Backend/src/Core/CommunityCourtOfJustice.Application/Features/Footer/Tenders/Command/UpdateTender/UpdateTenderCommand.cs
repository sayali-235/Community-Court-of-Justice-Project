using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.UpdateTender
{
    public record UpdateTenderCommand(int tenderId,UpdateTendersDto updateTendersDto) : IRequest<UpdateTendersDto>;
}
