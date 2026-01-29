using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Command.AddMenus
{
    public record AddMenusCommand(AddMenuDto addMenuDto) : IRequest<AddMenuDto>;
}
