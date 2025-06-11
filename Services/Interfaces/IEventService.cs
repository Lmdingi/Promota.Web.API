using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IEventService
    {
        Task<List<EventInformationDto>> GetAllEvents(); 
        Task<EventInformationDto> CreateEvent(EventInformationDto eventInformation);
    }
}
