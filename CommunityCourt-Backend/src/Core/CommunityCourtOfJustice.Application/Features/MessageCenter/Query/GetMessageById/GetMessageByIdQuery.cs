using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessageById
{
    public record GetMessageByIdQuery(int messageId) : IRequest<MessageCenterDto>;

}
