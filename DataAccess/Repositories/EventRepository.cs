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

        public async Task<bool> CreateEventAsync(Event newEvent)
        {
            _eventDbContext.Events.Add(newEvent);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }
    }
}
