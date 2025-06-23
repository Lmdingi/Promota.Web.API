using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
        public async Task<IActionResult> CreateEvent([FromBody] EventInformation eventModel)
        {
            try
            {
                var refreshToken = _authService.GetRefreshtokenFromRequest(Request);
                if (refreshToken == null)
                {
                    return Problem("User not found or token is invalid.", statusCode: StatusCodes.Status401Unauthorized);
                }

                eventModel.Creator.Id = refreshToken.UserId;
                var eventId = await _eventService.CreateEventAsync(eventModel);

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

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            try
            {
                var events = await _eventService.GetEventsAsync();

                foreach (var eventModel in events)
                {
                    //var creator = await _userService.GetUserInformationByUserIdAsync(eventModel.CreatorId);
                    //eventModel.Creator = creator;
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

    }
}


