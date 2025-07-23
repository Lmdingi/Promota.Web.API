using AutoMapper;
using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using DataAccess.Repositories;
using Microsoft.Extensions.Logging;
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
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public EventService(IEventRepository eventRepository, IUserRepository userRepository, IMapper mapper)
        {
            _eventRepository = eventRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<string> CreateEventAsync(EventModel eventModel, string creatorId)
        {
            var eventEntity = _mapper.Map<Event>(eventModel);

            eventEntity.Id = Guid.NewGuid().ToString();
            eventEntity.CreatorId = creatorId;

            eventEntity.Media.Id = Guid.NewGuid().ToString();
            eventEntity.MediaId = eventEntity.Media.Id;

            eventEntity.Location.Id = Guid.NewGuid().ToString();
            eventEntity.LocationId = eventEntity.Location.Id;


            var isCreated = await _eventRepository.CreateEventAsync(eventEntity);

            if (!isCreated)
            {
                throw new InvalidOperationException("Failed to create the event. Please try again later or contact support if the issue persists.");
            }
            return eventEntity.Id;
        }

        public async Task<string> UpdateEventAsync(EventModel eventModel, string creatorId)
        {
            var eventEntity = _mapper.Map<Event>(eventModel);
            eventEntity.Creator = await _userRepository.GetUserByUserId(creatorId);


            var isCreated = await _eventRepository.UpdateEventAsync(eventEntity);

            if (!isCreated)
            {
                throw new InvalidOperationException("Failed to update the event. Please try again later or contact support if the issue persists.");
            }
            return eventEntity.Id;
        }

        public async Task<EventModel> GetEventByIdAsync(string id)
        {
            var eventEntity = await _eventRepository.GetEventByIdAsync(id);
            var eventModel = _mapper.Map<EventModel>(eventEntity);
            return eventModel;
        }

        public async Task<List<EventModel>> GetEventsAsync()
        {
            var eventEntityList = await _eventRepository.GetEventsAsync();

            List<EventModel> events = new List<EventModel>();
            foreach (var eventEntity in eventEntityList)
            {
                var eventModel = _mapper.Map<EventModel>(eventEntity);            
                events.Add(eventModel);
            }

            return events;
        }

        public async Task<List<EventModel>> GetEventsByUserIdAsync(string userId)
        {
            var eventEntityList = await _eventRepository.GetEventsByUserIdAsync(userId);

            List<EventModel> events = new List<EventModel>();
            foreach (var eventEntity in eventEntityList)
            {
                var eventModel = _mapper.Map<EventModel>(eventEntity);
                events.Add(eventModel);
            }

            return events;
        }

        public async Task<bool> DeleteEventByIdAsync(string id)
        {
            var eventEntity = await _eventRepository.GetEventByIdAsync(id);

            if (eventEntity != null)
            {
                var isDeleted = await _eventRepository.DeleteEventByIdAsync(eventEntity);
                return isDeleted;
            } 
            
            return false;
        }
    }
}
