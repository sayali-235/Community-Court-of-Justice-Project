using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenusView {
    public record GetAllViewQuery() : IRequest<IEnumerable<MenuDto>> {
        public string? Title {
            get; set;
        }
        public int? LanguageId {
            get; set;
        }
        public string? SortBy {
            get; set;
        }
        public string? SortDirection {
            get; set;
        }
    }
}
