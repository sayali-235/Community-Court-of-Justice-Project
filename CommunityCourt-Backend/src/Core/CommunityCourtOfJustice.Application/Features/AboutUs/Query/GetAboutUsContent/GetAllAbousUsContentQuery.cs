using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent {
    public record GetAllAbousUsContentQuery() : IRequest<IEnumerable<AboutUsDto>>;
}
