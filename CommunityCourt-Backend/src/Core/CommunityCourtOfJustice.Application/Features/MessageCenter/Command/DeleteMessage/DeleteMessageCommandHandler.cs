using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Command;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.DeleteMessage
{
    public class DeleteMessageCommandHandler : IRequestHandler<DeleteMessageCommand, bool>
    {
        private readonly IMessageCenterRepository _messageCenterRepository;
        private readonly IMapper _mapper;
        public DeleteMessageCommandHandler(IMessageCenterRepository messageCenterRepository, IMapper mapper)
        {
            _messageCenterRepository = messageCenterRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _messageCenterRepository.GetMessageByIdAsync(request.messageId);
            if (getContent != null)
            {
                var result = await _messageCenterRepository.DeleteMessageAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
