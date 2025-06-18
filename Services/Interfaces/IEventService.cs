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
        Task<CreateEventResponseDto> CreateEventAsync(CreateEventRequestDto createEventDto, string userId);
    }
}
