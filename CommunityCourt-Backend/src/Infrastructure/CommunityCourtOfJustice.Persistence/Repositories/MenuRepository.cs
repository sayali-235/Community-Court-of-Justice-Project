using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Menus.Query;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories {
    public class MenuRepository : IMenuRepository {
        private readonly ApplicationDbContext _context;
        private readonly ILoggedInUserService _loggedInUserService;
        private readonly IPermissionRepository _permissionRepository;

        public MenuRepository(IPermissionRepository permissionRepository,ApplicationDbContext context, ILoggedInUserService loggedInUserService) {
            _context = context;
            _loggedInUserService = loggedInUserService;
            _permissionRepository = permissionRepository;
        }

        public async Task<List<Menu>> GetAllMenuSubmenuAsync(GetAllMenuWithSubmenuQuery request) {
            var query = _context.Menus
                .Include(m => m.Language)
                .Where(m => !m.IsDeleted)
                .AsQueryable();

            query = DynamicSearchHelper.ApplyDynamicFilters<Menu, GetAllMenuWithSubmenuQuery>(query, request);

            bool hasOtherFilters = !string.IsNullOrEmpty(request.Title) || request.LanguageId.HasValue;

            if (!request.ParentMenuId.HasValue && hasOtherFilters) {
                query = query.Where(m => m.ParentMenuId == null);
            } else {
                query = query.Where(m => m.ParentMenuId == request.ParentMenuId);
            }
            return await query.ToListAsync();
        }

        public async Task<List<Menu>> GetAllAsync() {
            //return await _context.Menus.Where(m => m.IsDeleted == false).ToListAsync();
            string? stringUserId = _loggedInUserService.UserId;


            if (stringUserId == null || stringUserId == "")
            {
                return await _context.Menus.Where(m => m.IsDeleted == false).ToListAsync();
            }

            int currentUserId = int.Parse(stringUserId);



            //var permittedMenuIds = await _context.UserRoles
            //   .Where(ur => ur.AdminUserId == currentUserId)
            //   .SelectMany(ur => ur.Role.RolePermissions)
            //   .Where(rp => rp.Permission.ModuleName == "Menu" && rp.Permission.Action == "View" && rp.Permission.MenuId != null)
            //   .Select(rp => rp.Permission.MenuId.Value)
            //   .Distinct()
            //   .ToListAsync();

            //var permittedMenuTitles = await _context.UserRoles
            //   .Where(ur => ur.AdminUserId == currentUserId)
            //   .SelectMany(ur => ur.Role.RolePermissions)
            //   .Select(rp => rp.Permission.ModuleName)
            //   .Distinct()
            //   .ToListAsync();

            //// Main menu query
            //var allMenues = await _context.Menus
            //.Include(m => m.Language)
            //.Where(m => permittedMenuTitles.Contains(m.Title) && m.ParentMenuId == null && !m.IsDeleted)
            //.OrderBy(m => m.DisplayOrder)
            //.ToListAsync();

            // Get User Role
            var user = await _context.AdminUsers
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.AdminUserId == currentUserId);
            var adminRole = "Admin";
            var userRole = await _context.Roles.Where(r => r.RoleName == adminRole).FirstOrDefaultAsync();

            var roleId = user.UserRoles.FirstOrDefault().RoleId;

            if (roleId == userRole.RoleId) {
                return await _context.Menus.Where(m => m.IsDeleted == false).ToListAsync();
            }

            // Step 1: Materialize permitted menu titles
            var permittedMenuTitles = await _context.UserRoles
                .Where(ur => ur.AdminUserId == currentUserId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.ModuleName)
                .Distinct()
                .ToListAsync(); // Executes independently and safely

            // Defensive check (optional)
            if (permittedMenuTitles == null || !permittedMenuTitles.Any())
                return new List<Menu>();

            // Step 2: Fetch all menus from DB
            var allMenusFromDb = await _context.Menus
                .Include(m => m.Language)
                .Where(m => m.ParentMenuId == null && !m.IsDeleted)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync(); // Full list — minimal EF translation issues

            // Step 3: Filter in-memory using permitted titles
            var filteredMenus = allMenusFromDb
                .Where(m => permittedMenuTitles.Contains(m.Title))
                .ToList();

            return filteredMenus;


            //var baseQuery = _context.Menus
            //    .Include(m => m.Language)
            //    .Where(m => m.ParentMenuId == null && !m.IsDeleted)
            //    .OrderBy(m => m.DisplayOrder)
            //    .AsQueryable();

            // Apply dynamic filters (if any)
            //var query = DynamicSearchHelper.ApplyDynamicFilters<Menu, GetAllMenusQuery>(baseQuery, request);

            //return baseQuery;

        }

        public async Task<List<Menu>> GetAllMenusAsync(GetAllMenusQuery request) {

            

            int currentUserId = int.Parse(_loggedInUserService.UserId);

            // Get User Role
            var user = await _context.AdminUsers
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.AdminUserId == currentUserId);

            if (user == null)
                return new List<Menu>();

            var roleId = user.UserRoles.FirstOrDefault().RoleId;

            //var permittedMenuIds = await _context.UserRoles
            //   .Where(ur => ur.AdminUserId == currentUserId)
            //   .SelectMany(ur => ur.Role.RolePermissions)
            //   .Where(rp => rp.Permission.ModuleName == "Menu" && rp.Permission.Action == "View" && rp.Permission.MenuId != null)
            //   .Select(rp => rp.Permission.MenuId.Value)
            //   .Distinct()
            //   .ToListAsync();

            var permittedMenuIds = await _context.UserRoles
               .Where(ur => ur.AdminUserId == currentUserId)
               .SelectMany(ur => ur.Role.RolePermissions)
               .Where(rp => rp.Permission.ModuleName == "Menu" && rp.Permission.IsView == true && rp.Permission.ModuleName != null)
               .Select(rp => rp.Permission.ModuleName)
               .Distinct()
               .ToListAsync();

            // Main menu query
            var baseQuery = _context.Menus
            .Include(m => m.Language)
            .Where(m => permittedMenuIds.Contains(m.Title) && m.ParentMenuId == null && !m.IsDeleted)
            .OrderBy(m => m.DisplayOrder)
            .AsQueryable();

            //var baseQuery = _context.Menus
            //    .Include(m => m.Language)
            //    .Where(m => m.ParentMenuId == null && !m.IsDeleted)
            //    .OrderBy(m => m.DisplayOrder)
            //    .AsQueryable();

            // Apply dynamic filters (if any)
            var query = DynamicSearchHelper.ApplyDynamicFilters<Menu, GetAllMenusQuery>(baseQuery, request);

            return await query.ToListAsync();


            // old

            //var baseQuery = _context.Menus
            //    .Include(c => c.Language)
            //    .Where(m => m.ParentMenuId == null && !m.IsDeleted)
            //    .OrderBy(m => m.DisplayOrder)
            //    .AsQueryable();
            //var query = DynamicSearchHelper.ApplyDynamicFilters<Menu, GetAllMenusQuery>(baseQuery, request);
            //return await query.ToListAsync();
        }

        public async Task<List<Menu>> GetSubMenusAsync(int parentMenuId) {
            return await _context.Menus
                .Where(m => m.ParentMenuId == parentMenuId && !m.IsDeleted)
                .Include(m => m.InverseParentMenu)
                .ToListAsync();
        }

        public async Task<Menu> AddMenuAsync(Menu menu) {
            if (menu.ParentMenuId != null) {
                var getmenubyid = await GetMenuByMenuIdAsync(menu.ParentMenuId.Value);
                var normalizedTitle = getmenubyid.Title.Trim().ToLower();
                if (normalizedTitle == "about us") {
                    AboutUsSection aboutUsSection = new AboutUsSection();
                    aboutUsSection.SectionName = menu.Title;
                    aboutUsSection.DisplayOrder = menu.DisplayOrder;
                    await _context.AboutUsSections.AddAsync(aboutUsSection);
                }
            }
            await _context.Menus.AddAsync(menu);
            await _context.SaveChangesAsync();
            return menu;
        }

        public async Task<Menu> UpdateMenuAsync(Menu menu) {
            //_context.Menus.Update(menu);
            //await _context.SaveChangesAsync();
            //return menu;
            var existingMenu = await _context.Menus.AsNoTracking()
        .FirstOrDefaultAsync(m => m.MenuId == menu.MenuId);

            if (existingMenu == null)
                throw new Exception("Menu not found.");

            _context.Menus.Update(menu);

            // Update permissions where old title matches
            var permissionsToUpdate = await _context.Permissions
                .Where(p => p.ModuleName == existingMenu.Title)
                .ToListAsync();

            foreach (var permission in permissionsToUpdate)
            {
                permission.ModuleName = menu.Title;
            }

            await _context.SaveChangesAsync();

            return menu;
        }

        public async Task<Menu> GetMenuByMenuIdAsync(int menuId) {
            return await _context.Menus.FindAsync(menuId);
        }

        public async Task<bool> DeleteMenuByMenuIdAsync(Menu menu) {
            //var allMenus = await _context.Menus.Where(c => c.IsDeleted == false).ToListAsync(); // Load all menus in memory for recursion

            //void SoftDelete(Menu m) {
            //    m.IsDeleted = true;
            //    _context.Menus.Update(m);

            //    var children = allMenus.Where(x => x.ParentMenuId == m.MenuId && !x.IsDeleted);
            //    foreach (var child in children) {
            //        SoftDelete(child);
            //    }
            //}

            //SoftDelete(menu);
            //return await _context.SaveChangesAsync() > 0;

            var allMenus = await _context.Menus
                            .Where(c => !c.IsDeleted)
                            .ToListAsync();

            var existingMenu = await _context.Menus.AsNoTracking()
                            .FirstOrDefaultAsync(m => m.MenuId == menu.MenuId);

            if (existingMenu == null)
                throw new Exception("Menu not found.");


            void SoftDelete(Menu m)
            {
                m.IsDeleted = true;
                _context.Menus.Update(m);

                var children = allMenus.Where(x => x.ParentMenuId == m.MenuId && !x.IsDeleted);
                foreach (var child in children)
                {
                    SoftDelete(child);
                }
            }

            // Perform recursive soft delete
            SoftDelete(menu);

            // Soft delete matching permissions


            var permissionsToUpdate = await _context.Permissions
                .Where(p => p.ModuleName == existingMenu.Title)
                .ToListAsync();


            foreach (var permission in permissionsToUpdate)
            {
                permission.IsDeleted = true;
                _context.Permissions.Update(permission);
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }

}
