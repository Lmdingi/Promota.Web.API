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
        Task<string> CreateEventAsync(EventInformation eventModel);
        Task<List<EventInformation>> GetEventsAsync();
    }
}
