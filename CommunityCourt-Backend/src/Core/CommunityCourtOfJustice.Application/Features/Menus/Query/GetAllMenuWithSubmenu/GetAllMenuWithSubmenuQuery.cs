using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu
{
    public record GetAllMenuWithSubmenuQuery : IRequest<List<MenuDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }
        public int? ParentMenuId { get; set; }

        
    }
}
