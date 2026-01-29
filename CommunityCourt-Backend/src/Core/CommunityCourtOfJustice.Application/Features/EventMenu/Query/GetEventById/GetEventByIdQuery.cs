using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetEventById
{
    public record GetEventByIdQuery(int eventId):IRequest<GetEventByIdDto>;
   
}
