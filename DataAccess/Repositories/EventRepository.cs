using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class EventRepository : IEventRepository
    {
        // props

        // fields
        private readonly EventDbContext _eventDbContext;

        // ctors
        public EventRepository(EventDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }

        public async Task<bool> CreateEventAsync(Event eventEntity)
        {            
            _eventDbContext.Events.Add(eventEntity);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }

        public async Task<bool> UpdateEventAsync(Event eventEntity)
        {
            _eventDbContext.Events.Update(eventEntity);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }

        public async Task<Event> GetEventByIdAsync(string id)
        {
            var eventEntity = await _eventDbContext.Events.FirstOrDefaultAsync(e => e.Id == id);

            return eventEntity;
        }

        public async Task<List<Event>> GetEventsAsync()
        {
            var allEvents = await _eventDbContext.Events.ToListAsync();
            return allEvents;
        }

        public async Task<IEnumerable<object>> GetEventsByUserIdAsync(string userId)
        {
            var allEvents = await _eventDbContext.Events.Where(e => e.CreatorId == userId).ToListAsync(); 

            return allEvents;
        }
    }
}
