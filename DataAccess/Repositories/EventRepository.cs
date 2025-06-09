using DataAccess.DbContexts;
using DataAccess.Domain;
using DataAccess.Interfaces;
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
        private readonly PromotaDbContext _promotaDbContext;

        // ctors
        public EventRepository(PromotaDbContext promotaDbContext)
        {
            _promotaDbContext = promotaDbContext;
        }

        public async Task<EventInformation> CreateEvent(EventInformation eventInformation)
        {
             _promotaDbContext.EventInformation.Update(eventInformation);
            _promotaDbContext.SaveChanges();

            return eventInformation;
        }

        // methods
        public async Task<List<EventInformation>> GetAllEvents()
        {
            var events = await _promotaDbContext.EventInformation.ToListAsync();

            return events;
        }
    }
}
