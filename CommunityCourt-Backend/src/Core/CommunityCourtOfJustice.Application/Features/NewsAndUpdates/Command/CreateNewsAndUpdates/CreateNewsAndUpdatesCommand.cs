using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.CreateNewsAndUpdates
{
    public record CreateNewsAndUpdatesCommand(CreateNewsAndUpdatesDto NewsDto) : IRequest<int>;
}
