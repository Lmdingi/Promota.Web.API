using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IEventService eventService, IUserService userService, IAuthService authService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _userService = userService;
            _authService = authService;
            _logger = logger;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventModel eventModel)
        {
            try
            {
                var refreshToken = _authService.GetRefreshtokenFromRequest(Request);
                if (refreshToken == null)
                {
                    return Problem("User not found or token is invalid.", statusCode: StatusCodes.Status401Unauthorized);
                }

                var eventId = await _eventService.CreateEventAsync(eventModel, refreshToken.UserId);

                return Ok(eventId);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in CreateEvent");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid input in CreateEvent");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in CreateEvent");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateEvent([FromBody] EventModel eventModel)
        {
            try
            {
                var refreshToken = _authService.GetRefreshtokenFromRequest(Request);
                if (refreshToken == null)
                {
                    return Problem("User not found or token is invalid.", statusCode: StatusCodes.Status401Unauthorized);
                }

                var eventId = await _eventService.UpdateEventAsync(eventModel, refreshToken.UserId);

                return Ok(eventId);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in UpdateEvent");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid input in UpdateEvent");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateEvent");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            try
            {
                var events = await _eventService.GetEventsAsync();

                foreach (var eventModel in events)
                {
                    eventModel.Creator = await _userService.GetCreatorByIdAsync(eventModel.Creator.Id);        
                }

                return Ok(events);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetEvents");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetEvents");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetEventsByUserId(string userId)
        {
            try
            {
                var events = await _eventService.GetEventsByUserIdAsync(userId);

                foreach (var eventModel in events)
                {
                    eventModel.Creator = await _userService.GetCreatorByIdAsync(eventModel.Creator.Id);
                }

                return Ok(events);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetEventsByUserId");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetEventsByUserId");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(string id)
        {
            try
            {
                var eventModel = await _eventService.GetEventByIdAsync(id);
                eventModel.Creator = await _userService.GetCreatorByIdAsync(eventModel.Creator.Id);    

                return Ok(eventModel);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetEventById");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetEventById");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventById(string id)
        {
            try
            {
                var iseDeleted = await _eventService.DeleteEventByIdAsync(id);

                return Ok(iseDeleted);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in DeleteEventById");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in DeleteEventById");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}