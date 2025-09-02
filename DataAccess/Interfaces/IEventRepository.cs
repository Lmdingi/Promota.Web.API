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
        Task<bool> CreateEventAsync(Event eventEntity);
        Task<bool> UpdateEventAsync(Event eventEntity);
        Task<Event> GetEventByIdAsync(string id);
        Task<List<Event>> GetEventsAsync();
        Task<List<Event>> GetEventsByUserIdAsync(string userId);
        Task<bool> DeleteEventByIdAsync(Event eventEntity);
        Task<int> GetUserEventsCountAsync(string userId);
    }
}
