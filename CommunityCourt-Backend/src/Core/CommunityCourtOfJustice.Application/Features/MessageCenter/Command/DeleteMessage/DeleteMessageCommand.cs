using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.DeleteMessage
{
    public record DeleteMessageCommand(int messageId) : IRequest<bool>;

}
