using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Domain;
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

        public async Task<EventInformationDomain> CreateEvent(EventInformationDomain eventInformation)
        {
             _promotaDbContext.EventInformation.Update(eventInformation);
            _promotaDbContext.SaveChanges();

            return eventInformation;
        }

        // methods
        public async Task<List<EventInformationDomain>> GetAllEvents()
        {
            var events = await _promotaDbContext.EventInformation.ToListAsync();

            return events;
        }
    }
}
