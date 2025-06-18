using AutoMapper;
using DataAccess.DbContexts;
using DataAccess.Interfaces;
using Services.Interfaces;
using Services.Models;
using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventData = DataAccess.Models.Entity.Event;

namespace Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public EventService(IEventRepository eventRepository, IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        public async Task<CreateEventResponseDto> CreateEventAsync(CreateEventRequestDto createEventDto, string userId)
        {
            var newEvent = new Event
            {
                Id = Guid.NewGuid().ToString(),
                Title = createEventDto.Title,
                EventDate = createEventDto.EventDate,
                CreatedAt = DateTime.Now,
                Location = createEventDto.Location,
                Price = createEventDto.Price,
                CreatorId = userId,
            };

            var newEventEntity = _mapper.Map<EventData>(newEvent);
            var isCreated = await _eventRepository.CreateEventAsync(newEventEntity);

            if (!isCreated)
            {
                throw new InvalidOperationException("Failed to create the event. Please try again later or contact support if the issue persists.");
            }

            return new CreateEventResponseDto
            {
                EventId = newEvent.Id,
            };
        }
     
    }
}
