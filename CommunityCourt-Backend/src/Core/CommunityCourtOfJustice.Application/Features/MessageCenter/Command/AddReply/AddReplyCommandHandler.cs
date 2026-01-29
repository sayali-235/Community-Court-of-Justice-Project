using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddMessage;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddReply
{
    public class AddReplyCommandHandler : IRequestHandler<AddReplyCommand, AddReplyDto>
    {
        private readonly IMessageCenterRepository _messageCenterRepository;
        private readonly IMapper _mapper;
        public AddReplyCommandHandler(IMessageCenterRepository messageCenterRepository, IMapper mapper)
        {
            _messageCenterRepository = messageCenterRepository;
            _mapper = mapper;
        }

        public async Task<AddReplyDto> Handle(AddReplyCommand request, CancellationToken cancellationToken)
        {
            var reply = new Message();
            _mapper.Map(request.addReplyDto, reply);
            var newsletterdata = await _messageCenterRepository.AddReply(request.messageId,reply);
            return request.addReplyDto;
        }
    }
}
