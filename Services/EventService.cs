using AutoMapper;
using DataAccess.DbContexts;
using DataAccess.Domain;
using DataAccess.Interfaces;
using Services.Dtos;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class EventService : IEventService
    {
        // props

        // fields
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        // ctors
        public EventService(IEventRepository eventRepository, IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        // methods
        public async Task<EventInformationDto> CreateEvent(EventInformationDto eventInformation)
        {
            try
            {
                var e = _mapper.Map<EventInformation>(eventInformation);

                var ev = await _eventRepository.CreateEvent(e);

                var ne = _mapper.Map<EventInformationDto>(ev);

                return ne;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<EventInformationDto>> GetAllEvents()
        {
            try
            {
                var events = await _eventRepository.GetAllEvents();

                var eventsInfo = new List<EventInformationDto>();

                foreach (var e in events)
                {
                    var ne = _mapper.Map<EventInformationDto>(e);                    
                    eventsInfo.Add(ne);
                }

                return eventsInfo;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
