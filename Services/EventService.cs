using AutoMapper;
using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using DataAccess.Repositories;
using Services.Interfaces;
using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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

        public async Task<string> CreateEventAsync(EventInformation eventModel)
        {
            var eventEntity = _mapper.Map<Event>(eventModel);

            var isCreated = await _eventRepository.CreateEventAsync(eventEntity);

            if (!isCreated)
            {
                throw new InvalidOperationException("Failed to create the event. Please try again later or contact support if the issue persists.");
            }
            return eventEntity.Id;
        }

        public async Task<List<EventInformation>> GetEventsAsync()
        {
            var eventEntityList = await _eventRepository.GetEventsAsync();

            List<EventInformation> events = new List<EventInformation>();
            foreach (var eventEntity in eventEntityList)
            {
                var eventModel = _mapper.Map<EventInformation>(eventEntity);
                events.Add(eventModel);
            }

            return events;
        }
    }
}
