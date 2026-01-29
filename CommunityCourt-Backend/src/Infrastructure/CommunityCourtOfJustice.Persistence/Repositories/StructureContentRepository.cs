using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByPageType;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetAllStructureContent;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetContentByStructureContentParentId;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class StructureContentRepository : IStructureContentRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public StructureContentRepository(ApplicationDbContext applicationDbContext,ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<StructureContent> AddStructureContentAsync(StructureContent structureContent)
        {
            structureContent.CreatedAt = DateTime.Now;
            structureContent.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.StructureContents.AddAsync(structureContent);
            await _applicationDbContext.SaveChangesAsync();
            return structureContent; 
        }
        public async Task<IEnumerable<GetAllStructureContentDto>> GetAllStructureContentAsync(GetAllStructureContentQuery request)
        {
            var result = _applicationDbContext.StructureContents
                .Include(x => x.Language)
                .Where(c => c.IsDeleted == false)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<StructureContent, GetAllStructureContentQuery>(result, request);

            if (request.isBackendApiCall != null)
            {
                var list = await query.Select(item => new GetAllStructureContentDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    Content = item.Content,
                    LanguageId = item.LanguageId,
                    LanguageName = item.Language != null ? item.Language.Name : null,
                    ImagePath = item.ImagePath,
                    PageUrl = item.PageUrl,
                    StructureContentParentId = item.StructureContentParentId,
                    PlanningMonitoringAndInformation = !string.IsNullOrWhiteSpace(item.PlanningMonitoringAndInformation)
                        ? "Planning Monitoring And Information"
                        : "N/A",
                    CommunicationAndInformation = !string.IsNullOrWhiteSpace(item.CommunicationAndInformation)
                        ? "Communication And Information"
                        : "N/A"
                }).ToListAsync();

                return list;
            }
            else
            {
                var list = await query.Select(item => new GetAllStructureContentDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    Content = item.Content,
                    LanguageId = item.LanguageId,
                    LanguageName = item.Language != null ? item.Language.Name : null,
                    ImagePath = item.ImagePath,
                    PageUrl = item.PageUrl,
                    StructureContentParentId = item.StructureContentParentId,
                    PlanningMonitoringAndInformation = item.PlanningMonitoringAndInformation,
                    CommunicationAndInformation = item.CommunicationAndInformation
                }).ToListAsync();

                return list;
            }
        }


        public async Task<StructureContent> GetStructureContentByIdAsync(int structureContentId)
        { 
            var content =await _applicationDbContext.StructureContents.FindAsync(structureContentId);
            return content;
        }

        public async Task<StructureContent> UpdateStructureContentAsync(StructureContent structureContent)
        { 
            structureContent.UpdatedAt = DateTime.Now;
            structureContent.UpdatedBy = int.Parse(_loggedInUserService.UserId) ;
            _applicationDbContext.StructureContents.Update(structureContent);
            await _applicationDbContext.SaveChangesAsync();
            return structureContent;
        }

        public async Task<bool> DeleteStructureContentAsync(StructureContent structureContent)
        {
            structureContent.DeletedAt = DateTime.Now;
            structureContent.DeletedBy = int.Parse(_loggedInUserService.UserId);
            structureContent.IsDeleted = true;
            _applicationDbContext.StructureContents.Update(structureContent);
            await _applicationDbContext.SaveChangesAsync();
            return true;    
        }

        public async Task<IEnumerable<StructureContent>> GetContentByStructureContentParentId(int structureContentParentId )
        {
            var content = await _applicationDbContext.StructureContents
                .Where(c => c.StructureContentParentId == structureContentParentId && c.IsDeleted == false)
                .ToListAsync();

            return content;
        }

    }
}
