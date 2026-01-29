using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Command.UpdateNoticeRegistration
{
    public class UpdateNoticeRegistrationCommandHandler : IRequestHandler<UpdateNoticeRegistrationCommand,UpdateNoticeOfRegistrationDto>
    {
        private readonly INoticeOfRegistration _noticeOfRegistration;
        private readonly IMapper _mapper;
        public UpdateNoticeRegistrationCommandHandler(INoticeOfRegistration noticeOfRegistration, IMapper mapper)
        {
            _noticeOfRegistration = noticeOfRegistration;
            _mapper = mapper;
        }

        public async Task<UpdateNoticeOfRegistrationDto> Handle(UpdateNoticeRegistrationCommand request, CancellationToken cancellationToken)
        {
            var getNoticeRegistration = await _noticeOfRegistration.GetNoticeRegistrationByIdAsync(request.noticeRegistrationId);
            if (getNoticeRegistration == null)
            {
                throw new Exception("Not found");
            }
            _mapper.Map(request.updateNoticeOfRegistrationDto, getNoticeRegistration);
            await _noticeOfRegistration.UpdateNoticeRegistrationAsync(getNoticeRegistration);
            return request.updateNoticeOfRegistrationDto;
        }
    }
}
