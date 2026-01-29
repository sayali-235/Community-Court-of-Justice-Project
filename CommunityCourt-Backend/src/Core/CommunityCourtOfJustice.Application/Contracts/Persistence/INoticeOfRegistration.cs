using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface INoticeOfRegistration
    {
        Task<IEnumerable<NoticeRegistration>> GetAllNoticeRegistrationAsync(GetAllNoticeRegistrationQuery request);
        Task<NoticeRegistration> GetNoticeRegistrationByIdAsync(int noticeRegistrationId);
        Task<NoticeRegistration> AddNoticeRegistrationAsync(NoticeRegistration noticeRegistration);
        Task<NoticeRegistration> UpdateNoticeRegistrationAsync(NoticeRegistration noticeRegistration);
        Task<bool> DeleteNoticeRegistrationAsync(NoticeRegistration noticeRegistration);
    }
}
