using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.AddSubscribe;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddMessage
{
    public class AddMessageCommandHandler : IRequestHandler<AddMessageCommand, MessageCenterDto>
    {
        private readonly IMessageCenterRepository _messageCenterRepository;
        private readonly IMapper _mapper;
        public AddMessageCommandHandler(IMessageCenterRepository messageCenterRepository, IMapper mapper)
        {
            _messageCenterRepository = messageCenterRepository;
            _mapper = mapper;
        }
        public async Task<MessageCenterDto> Handle(AddMessageCommand request, CancellationToken cancellationToken)
        {
            var message = new Message();
            _mapper.Map(request.messageCenterDto, message);
            var newsletterdata = await _messageCenterRepository.AddMessage(message);
            return request.messageCenterDto;
        }
    }
}
