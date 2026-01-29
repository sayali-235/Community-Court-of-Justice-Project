using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Command.AddMessage
{
    public record AddMessageCommand(MessageCenterDto messageCenterDto) : IRequest<MessageCenterDto>;

}
