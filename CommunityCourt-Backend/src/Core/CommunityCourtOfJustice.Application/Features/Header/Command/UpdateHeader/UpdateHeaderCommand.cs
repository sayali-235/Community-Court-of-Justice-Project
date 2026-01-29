using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.UpdateHeader {
    public record UpdateHeaderCommand(int headerId, UpdateHeaderDto updateHeaderDto) : IRequest<UpdateHeaderDto>;
}
