using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.AddNoticeRegistration
{
    public class AddNoticeRegistrationCommandHandler : IRequestHandler<AddNoticeRegistrationCommand, AddNoticeOfRegistrationDto>
    {
        private readonly INoticeOfRegistration _noticeOfRegistration;
        private readonly IMapper _mapper;
        public AddNoticeRegistrationCommandHandler(INoticeOfRegistration noticeOfRegistration, IMapper mapper)
        {
            _noticeOfRegistration = noticeOfRegistration;
            _mapper = mapper;
        }
        public async Task<AddNoticeOfRegistrationDto> Handle(AddNoticeRegistrationCommand request, CancellationToken cancellationToken)
        {
            var noticeRegistration = new NoticeRegistration();
            _mapper.Map(request.addNoticeOfRegistrationDto, noticeRegistration);
            await _noticeOfRegistration.AddNoticeRegistrationAsync(noticeRegistration);
            return request.addNoticeOfRegistrationDto;
        }
    }
}
