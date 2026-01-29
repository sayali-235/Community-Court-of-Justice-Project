using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetFAQById;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessageById
{
    public class GetMessageByIdQueryHandler : IRequestHandler<GetMessageByIdQuery, MessageCenterDto>
    {
        private readonly IMessageCenterRepository _messageCenterRepository;
        private readonly IMapper _mapper;

        public GetMessageByIdQueryHandler(IMessageCenterRepository messageCenterRepository, IMapper mapper)
        {
            _messageCenterRepository = messageCenterRepository;
            _mapper = mapper;
        }
        public async Task<MessageCenterDto> Handle(GetMessageByIdQuery request, CancellationToken cancellationToken)
        {
            var getMessage = await _messageCenterRepository.GetMessageByIdAsync(request.messageId);
            if (getMessage == null)
            {
                throw new Exception("FAQ not found");
            }
            return _mapper.Map<MessageCenterDto>(getMessage);
        }
    }
}
