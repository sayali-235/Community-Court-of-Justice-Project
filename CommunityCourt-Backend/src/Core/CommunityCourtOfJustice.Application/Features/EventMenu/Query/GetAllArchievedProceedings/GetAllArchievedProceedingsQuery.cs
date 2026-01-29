using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllArchievedProceedings
{
    public record GetAllArchievedProceedingsQuery() : IRequest<IEnumerable<GetEventByIdDto>>;
}
