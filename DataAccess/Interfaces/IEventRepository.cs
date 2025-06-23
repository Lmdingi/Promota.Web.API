using DataAccess.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IEventRepository
    {
        public Task<bool> CreateEventAsync(Event eventEntity);
        Task<List<Event>> GetEventsAsync();
    }
}
