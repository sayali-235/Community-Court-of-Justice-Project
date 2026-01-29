using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription
{
    public record DeleteSubscriptionCommand(int subscriptionId) : IRequest<bool>;

}
