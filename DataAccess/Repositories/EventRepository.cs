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
        private readonly EventDbContext _eventDbContext;

        public EventRepository(EventDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }

        public async Task<bool> CreateEventAsync(Event eventEntity)
        {
            eventEntity.CreatedAt = DateTime.Now;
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
            var allEvents = await _eventDbContext.Events
                    .Include(e => e.Location)
                    .Include(e => e.Media)
                    .Include(e => e.Creator)
                    .ToListAsync(); 
                return allEvents;       
        }

        public async Task<List<Event>> GetEventsByUserIdAsync(string userId)
        {
            var allEvents = await _eventDbContext.Events.Where(e => e.CreatorId == userId).ToListAsync(); 

            return allEvents;
        }

        public async Task<bool> DeleteEventByIdAsync(Event eventEntity)
        {
            _eventDbContext.Events.Remove(eventEntity);
            var isDeleted = await _eventDbContext.SaveChangesAsync();

            return isDeleted > 0;
        }

        public async Task<int> GetUserEventsCountAsync(string userId)
        {
            return await _eventDbContext.Events.CountAsync(e => e.CreatorId == userId);
        }
    }
}
