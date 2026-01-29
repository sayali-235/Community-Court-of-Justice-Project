using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuWithChildren
{
    public record GetSubMenusByParentIdQuery(int ParentMenuId) : IRequest<List<MenuDto>>;
}
