using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentByMenuId;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimedia;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories {
    public class AboutUsRepository : IAboutUsRepository 
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public AboutUsRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService) {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        //public async Task<AboutUsContent> AddAboutUsContentAsync(AboutUsContent aboutUsContent) {

        //    await _applicationDbContext.AboutUsContents.AddAsync(aboutUsContent);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return aboutUsContent;
        //}
        public async Task<AboutUsContent> AddAboutUsContentAsync(AboutUsContent aboutUsContent)
        {
            aboutUsContent.CreatedBy = int.Parse(_loggedInUserService.UserId);
            // 1. Get the menu name of the current content
            var currentMenu = await _applicationDbContext.Menus
                .FirstOrDefaultAsync(m => m.MenuId == aboutUsContent.MenuId);

            if (currentMenu == null)
                throw new Exception("Original Menu not found.");

            // 2. Find all other menus that have the same name (but different IDs)
            var duplicateMenus = await _applicationDbContext.Menus
                .Where(m => m.Title == currentMenu.Title && m.MenuId != currentMenu.MenuId)
                .ToListAsync();

            // 3. Add the original content
            await _applicationDbContext.AboutUsContents.AddAsync(aboutUsContent);

            // 4. Add a copy of the content for each of those duplicate menus
            foreach (var menu in duplicateMenus)
            {
                var duplicateContent = new AboutUsContent
                {
                    Title = aboutUsContent.Title,
                    LanguageId = aboutUsContent.LanguageId,
                    Content = aboutUsContent.Content,
                    AboutUsSectionId = aboutUsContent.AboutUsSectionId, // 👈 keep same section ID
                    MenuId = menu.MenuId,                                   // 👈 assign different menu
                    CreatedBy = aboutUsContent.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };

                await _applicationDbContext.AboutUsContents.AddAsync(duplicateContent);
            }
            await _applicationDbContext.SaveChangesAsync();

            return aboutUsContent;
        }


        //public async Task<bool> DeleteAboutUsContentAsync(AboutUsContent aboutUsContent) {
        //    aboutUsContent.IsDeleted = true;
        //    _applicationDbContext.AboutUsContents.Update(aboutUsContent);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return true;
        //}

        public async Task<bool> DeleteAboutUsContentAsync(AboutUsContent aboutUsContent)
        {
            // 2. Find all duplicate entries (excluding the original) using original Title and LanguageId
            var duplicateEntries = await _applicationDbContext.AboutUsContents
                .Where(c =>
                    c.AboutUsContentId != aboutUsContent.AboutUsContentId &&
                    c.Title == aboutUsContent.Title &&
                    c.LanguageId == aboutUsContent.LanguageId &&
                    c.IsDeleted == false)
                .ToListAsync();

            // 3. Soft delete all duplicates
            foreach (var duplicate in duplicateEntries)
            {

                duplicate.IsDeleted = true;
                duplicate.DeletedBy = int.Parse(_loggedInUserService.UserId);
                duplicate.DeletedAt = DateTime.UtcNow;
            }
            aboutUsContent.DeletedAt = DateTime.UtcNow;
            aboutUsContent.DeletedBy = int.Parse(_loggedInUserService.UserId);
            aboutUsContent.IsDeleted = true;

            _applicationDbContext.AboutUsContents.Update(aboutUsContent);
            _applicationDbContext.AboutUsContents.UpdateRange(duplicateEntries);
            return await _applicationDbContext.SaveChangesAsync()>0;
        }


        public async Task<AboutUsContent> GetAboutUsContentByIdAsync(int aboutUsContentId) {
            var content = await _applicationDbContext.AboutUsContents.FindAsync(aboutUsContentId);
            return content;
        }

        public async Task<AboutUsContent> GetAboutUsContentByContentAndSectionIdAsync(int sectionId, int aboutUsContentId)
        {
            return await _applicationDbContext.AboutUsContents
                .FirstOrDefaultAsync(c => c.AboutUsContentId == aboutUsContentId && c.AboutUsSectionId == sectionId);
        }


        public async Task<IEnumerable<AboutUsContent>> GetAllAboutUsContentAsync() {

            return await _applicationDbContext.AboutUsContents.Where(c=>c.IsDeleted==false).ToListAsync();
        }

        public async Task<IEnumerable<AboutUsSection>> GetAllAboutUsSectionsAsync() {
            return await _applicationDbContext.AboutUsSections.ToListAsync();
        }

        //public async Task<AboutUsContent> UpdateAboutUsContentAsync(AboutUsContent aboutUsContent) {
        //    _applicationDbContext.AboutUsContents.Update(aboutUsContent);
        //    await _applicationDbContext.SaveChangesAsync();
        //    return aboutUsContent;
        //}

        public async Task<AboutUsContent> UpdateAboutUsContentAsync(AboutUsContent aboutUsContent)
        {
            aboutUsContent.UpdatedBy = int.Parse(_loggedInUserService.UserId);  
            // 1. Fetch original record from DB before it's updated
            var existingContent = await _applicationDbContext.AboutUsContents
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.AboutUsContentId == aboutUsContent.AboutUsContentId);

            if (existingContent == null)
                throw new Exception("Content not found.");

            // 2. Find duplicates based on the original record's Title and LanguageId
            var duplicateEntries = await _applicationDbContext.AboutUsContents
                .Where(c =>
                    c.AboutUsContentId != aboutUsContent.AboutUsContentId &&
                    c.Title == existingContent.Title &&
                    c.LanguageId == existingContent.LanguageId &&
                    c.IsDeleted == false)
                .ToListAsync();

            // 3. Apply updated values to the duplicates
            foreach (var duplicate in duplicateEntries)
            {
                duplicate.Title = aboutUsContent.Title;
                duplicate.LanguageId = aboutUsContent.LanguageId;
                duplicate.Content = aboutUsContent.Content;
                duplicate.AboutUsSectionId = aboutUsContent.AboutUsSectionId;
                duplicate.ImagePath = aboutUsContent.ImagePath;
                //duplicate.MenuId = aboutUsContent.MenuId;
                duplicate.UpdatedBy = aboutUsContent.UpdatedBy;
                duplicate.UpdatedAt = DateTime.UtcNow;

                _applicationDbContext.AboutUsContents.Update(duplicate);
            }

            // 4. Update the original
            aboutUsContent.UpdatedAt = DateTime.UtcNow;
            _applicationDbContext.AboutUsContents.Update(aboutUsContent);

            // 5. Save everything
            await _applicationDbContext.SaveChangesAsync();

            return aboutUsContent;
        }


        //public async Task<IEnumerable<AboutUsContent>> GetAboutUsContentBySectionIdAsync(int sectionId)
        //{
        //    return await _applicationDbContext.AboutUsContents.Where(c=>c.AboutUsSectionId==sectionId && c.IsDeleted == false).ToListAsync();
        //}

        public async Task<IEnumerable<AboutUsContent>> GetAboutUsContentBySectionIdAsync(int sectionId, GetAboutUsContentBySectionIdQuery request)
        {
            var baseQuery = _applicationDbContext.AboutUsContents
                            .Include(c => c.Language)
                            .Where(c => c.AboutUsSectionId == sectionId && c.IsDeleted == false)
                            .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<AboutUsContent, GetAboutUsContentBySectionIdQuery>(baseQuery, request);

            var contents = await query.ToListAsync();

            var uniqueContents = contents
                .GroupBy(c => new { c.Title, c.LanguageId })
                .Select(g => g.First());

            return uniqueContents;
        }

        //public async Task<IEnumerable<AboutUsContent>> GetAboutUsContentBySectionIdAsync(int sectionId)
        //{
        //    var contents = await _applicationDbContext.AboutUsContents
        //        .Where(c => c.AboutUsSectionId == sectionId && c.IsDeleted == false)
        //        .ToListAsync();

        //    var uniqueContents = contents
        //        .GroupBy(c => new { c.Title, c.LanguageId }) // group by Title + LanguageId
        //        .Select(g => g.First()) // pick the first entry from each group
        //        .AsQueryable();

        //    return uniqueContents;
        //}


        public async Task<IEnumerable<AboutUsContent>> GetContentByMenuIdAsync(int menuId,GetAboutUsContentByMenuIdQuery request)
        {
            var newc= await _applicationDbContext.AboutUsContents
                     .Where(c => c.MenuId == menuId)
                     .ToListAsync();

            //var baseQuery = _applicationDbContext.AboutUsContents
            //                .Where(c => c.MenuId == menuId && c.IsDeleted == false)
            //                .AsQueryable();

            //var query = DynamicSearchHelper.ApplyDynamicFilters<AboutUsContent, GetAboutUsContentByMenuIdQuery>(baseQuery, request);

            //var newc = await query.ToListAsync();
            return newc;
        }

        public async Task<IEnumerable<AboutUsContent>> GetContentByMenuIdandLanguageIdAsync(int menuId,int languageId)
        {
            return await _applicationDbContext.AboutUsContents
                     .Where(c => c.MenuId == menuId
                              && c.IsDeleted == false
                              && c.LanguageId == languageId)
                     .ToListAsync();
        }

        public async Task<int> GetContentBySectionIdAndLanguageId(int sectionId, int languageId)
        {
            var result=await _applicationDbContext.AboutUsContents.Where(c=>c.AboutUsSectionId== sectionId && c.LanguageId==languageId).FirstOrDefaultAsync();
            return result.MenuId;
        }
    }
}
