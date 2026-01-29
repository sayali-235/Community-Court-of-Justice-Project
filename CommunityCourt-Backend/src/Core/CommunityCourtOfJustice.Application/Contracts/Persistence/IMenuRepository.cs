using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.Menus.Query;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenusView;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence {
    public interface IMenuRepository {
        Task<List<Menu>> GetAllMenuSubmenuAsync(GetAllMenuWithSubmenuQuery request);
        Task<List<Menu>> GetAllAsync();
        Task<List<Menu>> GetAllMenusAsync(GetAllMenusQuery request);
        Task<Menu> GetMenuByMenuIdAsync(int menuId);
        Task<List<Menu>> GetSubMenusAsync(int parentMenuId);
        Task<Menu> AddMenuAsync(Menu menu);
        Task<Menu> UpdateMenuAsync(Menu menu);
        Task<bool> DeleteMenuByMenuIdAsync(Menu menu);
    }

}
