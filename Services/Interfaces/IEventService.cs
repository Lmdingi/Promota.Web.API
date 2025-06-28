using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IEventService
    {
        Task<string> CreateEventAsync(EventModel eventModel, string creatorId);
        Task<bool> DeleteEventByIdAsync(string id);
        Task<EventModel> GetEventByIdAsync(string id);
        Task<List<EventModel>> GetEventsAsync();
        Task<List<EventModel>> GetEventsByUserIdAsync(string userId);
        Task<string> UpdateEventAsync(EventModel eventModel, string creatorId);
    }
}
