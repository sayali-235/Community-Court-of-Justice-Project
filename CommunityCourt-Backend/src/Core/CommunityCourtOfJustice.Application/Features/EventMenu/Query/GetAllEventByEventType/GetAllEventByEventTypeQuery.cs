using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllEventByEventType {
    public record GetAllEventByEventTypeQuery(string eventType = "") : IRequest<IEnumerable<GetAllEventByEventTypeDto>> {

        public string? Title { get; set; } = null!; 
        public int? LanguageId {
            get; set;
        }

    }
}
