using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.EventMenu.Query.GetAllEventByEventType;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class EventRepository : IEventRepository {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public EventRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService) {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }
        public async Task<Event> AddEventAsync(Event events)
        { 
            events.CreatedAt= DateOnly.FromDateTime(DateTime.UtcNow); 
            events.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Events.AddAsync(events);
            await _applicationDbContext.SaveChangesAsync();
            return events;
        }

        public async Task<bool> DeleteEventAsync(Event events) {
            events.DeletedAt = DateTime.Now;
            //events.DeletedBy = int.Parse(_loggedInUserService.UserId);
            events.DeletedBy = 7;
            events.IsDeleted = true;
            _applicationDbContext.Events.Update(events);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Event>> GetAllEventByEventTypeAsync(GetAllEventByEventTypeQuery request, string eventType = "") {
            if (eventType == "") {
                var baseQuery = _applicationDbContext.Events.Include(x => x.Language).Include(x => x.Case).Where(c => c.IsDeleted == false).AsQueryable();
                var query = DynamicSearchHelper.ApplyDynamicFilters<Event, GetAllEventByEventTypeQuery>(baseQuery, request).OrderByDescending(e => e.EventDate);
                return await query.ToListAsync();
            } else {
                var baseQuery = _applicationDbContext.Events.Include(x => x.Language).Include(x => x.Case).Where(c => c.Event_Type == eventType && c.IsDeleted == false).AsQueryable();
                var query = DynamicSearchHelper.ApplyDynamicFilters<Event, GetAllEventByEventTypeQuery>(baseQuery, request).OrderByDescending(e => e.EventDate);
                return await query.ToListAsync();
            }
        }

        public async Task<IEnumerable<Event>> GetAllArchievedProceedingsAsync()
        {
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);

            return await _applicationDbContext.Events
                .Where(c => !c.IsDeleted && c.EventDate != null && c.EventDate <= sixMonthsAgo && c.Event_Type == "International Conference").OrderByDescending(e => e.EventDate)
                .ToListAsync();
        }

        public async Task<Event> GetEventByIdAsync(int eventId) {
            var content = await _applicationDbContext.Events.FindAsync(eventId);
            return content;
        }

        public async Task<Event> UpdateEventAsync(Event events) {
            events.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            events.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Events.Update(events);
            await _applicationDbContext.SaveChangesAsync();
            return events;
        }
    }
}
