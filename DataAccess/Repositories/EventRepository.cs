using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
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
            eventEntity.Id = Guid.NewGuid().ToString();
            eventEntity.CreatedAt = DateTime.Now;
            
            _eventDbContext.Events.Add(eventEntity);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }

        public async Task<List<Event>> GetEventsAsync()
        {
            var allEvents = await _eventDbContext.Events.ToListAsync();
            return allEvents;
        }
    }
}
