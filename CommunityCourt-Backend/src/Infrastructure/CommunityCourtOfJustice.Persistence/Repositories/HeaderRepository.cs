using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetAllFAQ;
using CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class HeaderRepository : IHeaderRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;

        public HeaderRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<CourtInformation> AddHeaderAsync(CourtInformation header)
        {
            header.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.CourtInformations.AddAsync(header);
            await _applicationDbContext.SaveChangesAsync();
            return header;
        }

        public async Task<bool> DeleteHeaderAsync(CourtInformation header)
        {
            header.IsDeleted = true;
            header.DeletedAt = DateTime.UtcNow;
            header.DeletedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.CourtInformations.Update(header);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CourtInformation>> GetHeaderAsync()
        {
            return await _applicationDbContext
                .CourtInformations.Where(c => c.IsDeleted == false)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            //var baseQuery = await _applicationDbContext.CourtInformations
            //.Where(c => c.IsDeleted == false)
            //.AsQueryable();
            //.OrderByDescending(c => c.CreatedAt)
            //.ToListAsync();

            //var baseQuery = _applicationDbContext.CourtInformations
            //    .Where(x => !x.IsDeleted)
            //    .AsQueryable();

            //var query = DynamicSearchHelper.ApplyDynamicFilters<CourtInformation, GetAllHeaderQuery>(baseQuery, request);

            //return await query.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<HeaderDto>> GetAllHeaderAsync(
            GetAllHeaderQuery request,
            CancellationToken cancellationToken
        )
        {
            //var baseQuery = await _applicationDbContext.CourtInformations
            //.Where(c => c.IsDeleted == false)
            //.AsQueryable();
            //.OrderByDescending(c => c.CreatedAt)
            //.ToListAsync();

            var baseQuery = _applicationDbContext
                .CourtInformations.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                CourtInformation,
                GetAllHeaderQuery
            >(baseQuery, request);

            //return await query.ToListAsync(cancellationToken);

            return await query
                .Select(x => new HeaderDto
                {
                    CourtInfoId = x.CourtInfoId,
                    LogoPath = x.LogoPath,
                    LanguageId = x.Language.Id, // Assuming LanguageId is the correct property
                    CourtInfo = x.CourtInfo,
                    Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
                })
                .ToListAsync(cancellationToken);

            //.ToListAsync(cancellationToken);
        }

        public async Task<CourtInformation> GetHeaderByIdAsync(int headerId)
        {
            var header = await _applicationDbContext
                .CourtInformations.Where(v => v.IsDeleted == false && v.CourtInfoId == headerId)
                .FirstOrDefaultAsync();

            return header;
        }

        public async Task<CourtInformation> UpdateHeaderAsync(CourtInformation header)
        {
            header.UpdatedAt = DateTime.UtcNow;
            header.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.CourtInformations.Update(header);
            await _applicationDbContext.SaveChangesAsync();

            return header;
        }

        public async Task<IEnumerable<FAQ>> GetAllFAQsAsync(GetAllFAQQuery request)
        {
            var baseQuery = _applicationDbContext.FAQs.Include(c => c.Language).Where(c => c.IsDeleted == false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<FAQ, GetAllFAQQuery>(baseQuery, request);
            return await query.ToListAsync();
        }

        public async Task<FAQ> GetFAQByIdAsync(int faqId)
        {
            return await _applicationDbContext
                .FAQs.Where(c => c.IsDeleted == false && c.FAQId == faqId)
                .FirstOrDefaultAsync();
        }

        public async Task<FAQ> AddFAQAsync(FAQ faq)
        {
            faq.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.FAQs.AddAsync(faq);
            await _applicationDbContext.SaveChangesAsync();
            return faq;
        }

        public async Task<FAQ> UpdateFAQAsync(FAQ faq)
        {
            faq.UpdatedAt = DateTime.UtcNow;
            faq.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.FAQs.Update(faq);
            await _applicationDbContext.SaveChangesAsync();
            return faq;
        }

        public async Task<bool> DeleteFAQAsync(FAQ faq)
        {
            faq.IsDeleted = true;
            faq.DeletedBy = int.Parse(_loggedInUserService.UserId);
            faq.DeletedAt = DateTime.Now;
            _applicationDbContext.FAQs.Update(faq);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }
    }
}
