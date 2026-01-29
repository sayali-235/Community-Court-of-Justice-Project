using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent
{
    public record UpdateAboutUsContentCommand(int aboutUsContentId,UpdateAboutUsContentDto updateAboutUsContentDto) : IRequest<UpdateAboutUsContentDto>;
}
