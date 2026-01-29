using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Command.UpdateEvent
{
    public record UpdateEventCommand(int eventId, UpdateEventDto updateEventDto):IRequest<UpdateEventDto>;
   
}
