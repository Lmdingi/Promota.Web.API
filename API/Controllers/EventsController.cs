using DataAccess.DbContexts;
using DataAccess.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Dtos;
using Services.Interfaces;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        // props

        // fields
        private readonly IEventService _eventService;
        private readonly ILogger<EventsController> _logger;

        // ctors
        public EventsController(IEventService eventService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }
        // methods
        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateEvent([FromBody] EventInformationDto eventInformationDto)
        {
            try
            {
                var even = await _eventService.CreateEvent(eventInformationDto);
                return Ok(even);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Reader, Writer")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Get all events invoked");
                var events = await _eventService.GetAllEvents();
                return Ok(events);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Can not get all events, {ex.Message}");
                return BadRequest(ex.Message);
            }
        }
    }
}