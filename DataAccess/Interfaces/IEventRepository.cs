using DataAccess.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IEventRepository
    {
        Task<List<EventInformation>> GetAllEvents();
        Task<EventInformation> CreateEvent(EventInformation eventInformation);
    }
}
