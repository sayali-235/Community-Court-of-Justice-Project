using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.AddSubscribe
{

    public record AddSubscribeCommand(NewsLetterDto newsLetterDto) : IRequest<string>;

}
