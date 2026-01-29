using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetNoticeRegistrationById
{
    public class GetNoticeRegistrationByIdQueryHandler : IRequestHandler<GetNoticeRegistrationByIdQuery,NoticeOfRegistrationDto>
    {
        private readonly INoticeOfRegistration _noticeOfRegistration;
        private readonly IMapper _mapper;
        public GetNoticeRegistrationByIdQueryHandler(INoticeOfRegistration noticeOfRegistration, IMapper mapper)
        {
            _noticeOfRegistration = noticeOfRegistration;
            _mapper = mapper;
        }

        public async Task<NoticeOfRegistrationDto> Handle(GetNoticeRegistrationByIdQuery request, CancellationToken cancellationToken)
        {
            var getNoticeRegistration = await _noticeOfRegistration.GetNoticeRegistrationByIdAsync(request.noticeRegistrationId);
            if (getNoticeRegistration == null)
            {
                throw new Exception("not found");
            }
            return _mapper.Map<NoticeOfRegistrationDto>(getNoticeRegistration);
        }
    }
}
