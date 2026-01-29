using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.UpdateNewsLetterSubscription
{
    public record UpdateNewsLetterSubscriptionCommand(int newsLetterId, NewsLetterDto newsLetterDto) : IRequest<NewsLetterDto>;

}
