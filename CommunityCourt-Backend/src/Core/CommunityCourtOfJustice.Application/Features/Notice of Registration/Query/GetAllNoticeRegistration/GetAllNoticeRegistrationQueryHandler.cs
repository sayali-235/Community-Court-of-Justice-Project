using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration
{
    public class GetAllNoticeRegistrationQueryHandler : IRequestHandler<GetAllNoticeRegistrationQuery, IEnumerable<NoticeOfRegistrationDto>>
    {
        private readonly INoticeOfRegistration _noticeOfRegistration;
        private readonly IMapper _mapper;
        public GetAllNoticeRegistrationQueryHandler(INoticeOfRegistration noticeOfRegistration, IMapper mapper)
        {
            _noticeOfRegistration = noticeOfRegistration;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NoticeOfRegistrationDto>> Handle(GetAllNoticeRegistrationQuery request, CancellationToken cancellationToken)
        {
            var getNoticeAndRegistration = await _noticeOfRegistration.GetAllNoticeRegistrationAsync(request);
            if (getNoticeAndRegistration == null)
            {
                throw new Exception("not found");
            }
            return _mapper.Map<IEnumerable<NoticeOfRegistrationDto>>(getNoticeAndRegistration);
        }
    }
}
