using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessages
{
    public class GetMessagesQueryHandler : IRequestHandler<GetMessagesQuery, IEnumerable<MessageCenterDto>>
    {
        private readonly IMessageCenterRepository _messageCenterRepository;
        private readonly IMapper _mapper;
        public GetMessagesQueryHandler(IMessageCenterRepository messageCenterRepository, IMapper mapper)
        {
            _messageCenterRepository = messageCenterRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MessageCenterDto>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
        {
            var allmessages = await _messageCenterRepository.GetMessagesandQuestions(request);
            var getmessages = _mapper.Map<IEnumerable<MessageCenterDto>>(allmessages);
            return getmessages;
        }
    }
}
