using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddReply
{
    public record AddReplyCommand(int messageId,AddReplyDto addReplyDto) : IRequest<AddReplyDto>;

}
