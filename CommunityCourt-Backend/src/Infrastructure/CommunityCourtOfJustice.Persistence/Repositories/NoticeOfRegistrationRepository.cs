using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class NoticeOfRegistrationRepository : INoticeOfRegistration
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public NoticeOfRegistrationRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<NoticeRegistration> AddNoticeRegistrationAsync(NoticeRegistration noticeRegistration)
        {
            await _applicationDbContext.NoticeRegistrations.AddAsync(noticeRegistration);
            await _applicationDbContext.SaveChangesAsync();
            return noticeRegistration;
        }

        public async Task<bool> DeleteNoticeRegistrationAsync(NoticeRegistration noticeRegistration)
        {
            noticeRegistration.IsDeleted = true;
            noticeRegistration.DeletedAt = DateTime.Now;
            noticeRegistration.DeletedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.NoticeRegistrations.Update(noticeRegistration);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<NoticeRegistration>> GetAllNoticeRegistrationAsync(GetAllNoticeRegistrationQuery request)
        {
            var baseQuery = _applicationDbContext.NoticeRegistrations
                        .Include(c=>c.Language)
                        .Where(n => n.IsDeleted == false)
                        .AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<NoticeRegistration, GetAllNoticeRegistrationQuery>(baseQuery, request);
            return await query.ToListAsync();
        }

        public async Task<NoticeRegistration> GetNoticeRegistrationByIdAsync(int noticeRegistrationId)
        {
            return await _applicationDbContext.NoticeRegistrations.Where(n => n.IsDeleted == false && n.Id == noticeRegistrationId).FirstOrDefaultAsync();
        }

        public async Task<NoticeRegistration> UpdateNoticeRegistrationAsync(NoticeRegistration noticeRegistration)
        {
            _applicationDbContext.NoticeRegistrations.Update(noticeRegistration);
            await _applicationDbContext.SaveChangesAsync();
            return noticeRegistration;
        }
    }
}
