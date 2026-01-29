using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.DeleteNewsAndUpdates
{
    public record DeleteNewsAndUpdateCommand(int Id) : IRequest<bool>;
}
