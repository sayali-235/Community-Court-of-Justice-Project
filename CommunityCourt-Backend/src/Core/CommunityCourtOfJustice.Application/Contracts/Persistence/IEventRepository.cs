using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllEventByEventType;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence {
    public interface IEventRepository {
        Task<Event> AddEventAsync(Event events);
        Task<IEnumerable<Event>> GetAllEventByEventTypeAsync(GetAllEventByEventTypeQuery request, string eventType = "");
        Task<IEnumerable<Event>> GetAllArchievedProceedingsAsync();
        Task<Event> UpdateEventAsync(Event events);
        Task<Event> GetEventByIdAsync(int eventId);
        Task<bool> DeleteEventAsync(Event events);

    }
}
