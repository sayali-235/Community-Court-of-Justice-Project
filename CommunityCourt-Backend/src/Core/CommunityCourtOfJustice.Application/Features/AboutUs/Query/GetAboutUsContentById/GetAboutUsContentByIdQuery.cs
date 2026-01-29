using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentById
{
    public record GetAboutUsContentByIdQuery(int aboutUsContentId) : IRequest<AboutUsDto>;
}
