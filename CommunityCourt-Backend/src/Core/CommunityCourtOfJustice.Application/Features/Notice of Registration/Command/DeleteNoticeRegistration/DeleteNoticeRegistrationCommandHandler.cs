using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.DeleteNoticeRegistration
{
    public class DeleteNoticeRegistrationCommandHandler : IRequestHandler<DeleteNoticeRegistrationCommand,bool>
    {
        private readonly INoticeOfRegistration _noticeOfRegistration;
        private readonly IMapper _mapper;
        public DeleteNoticeRegistrationCommandHandler(INoticeOfRegistration noticeOfRegistration, IMapper mapper)
        {
            _noticeOfRegistration = noticeOfRegistration;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteNoticeRegistrationCommand request, CancellationToken cancellationToken)
        {
            var getNoticeRegistration = await _noticeOfRegistration.GetNoticeRegistrationByIdAsync(request.noticeRegistrationId);
            if(getNoticeRegistration == null)
            {
                throw new Exception("not found");
            }
            return await _noticeOfRegistration.DeleteNoticeRegistrationAsync(getNoticeRegistration);
        }
    }
}
