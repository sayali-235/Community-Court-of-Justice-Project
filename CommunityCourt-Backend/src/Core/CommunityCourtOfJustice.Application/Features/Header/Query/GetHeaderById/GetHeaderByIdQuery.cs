using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Query.GetHeaderById {
    public record GetHeaderByIdQuery(int headerId) : IRequest<HeaderDto>;
}
