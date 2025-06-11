using DataAccess.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IEventRepository
    {
        Task<List<EventInformationDomain>> GetAllEvents();
        Task<EventInformationDomain> CreateEvent(EventInformationDomain eventInformation);
    }
}
