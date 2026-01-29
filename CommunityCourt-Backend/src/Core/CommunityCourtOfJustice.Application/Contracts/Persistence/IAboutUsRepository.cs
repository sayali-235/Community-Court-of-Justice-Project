using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentByMenuId;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IAboutUsRepository {
        Task<IEnumerable<AboutUsContent>> GetAllAboutUsContentAsync();
        Task<AboutUsContent> AddAboutUsContentAsync(AboutUsContent aboutUsContent);
        Task<AboutUsContent> UpdateAboutUsContentAsync(AboutUsContent aboutUsContent);
        Task<AboutUsContent> GetAboutUsContentByContentAndSectionIdAsync(int sectionId, int aboutUsContentId);
        Task<AboutUsContent> GetAboutUsContentByIdAsync(int aboutUsContentId);
        Task<IEnumerable<AboutUsContent>> GetAboutUsContentBySectionIdAsync(int sectionId,GetAboutUsContentBySectionIdQuery request);
        Task<bool> DeleteAboutUsContentAsync(AboutUsContent aboutUsContent);
        Task<IEnumerable<AboutUsSection>> GetAllAboutUsSectionsAsync();
        Task<IEnumerable<AboutUsContent>> GetContentByMenuIdAsync(int menuId,GetAboutUsContentByMenuIdQuery request);
        Task<IEnumerable<AboutUsContent>> GetContentByMenuIdandLanguageIdAsync(int menuId, int languageId);
        Task<int> GetContentBySectionIdAndLanguageId(int sectionId, int languageId);
    }
}
