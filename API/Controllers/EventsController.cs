using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Dtos;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IUserService _userService;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IEventService eventService, IUserService userService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _userService = userService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequestDto createEventDto)
        {
            try
            {
                var userId = _userService.GetUserIdFromRefreshTokenByRequest(Request);
                if (userId == null)
                {
                    throw new ArgumentException("User is not found");
                }

                var createEventResponseDto = await _eventService.CreateEventAsync(createEventDto, userId);

                return Ok(createEventResponseDto);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError($"CreateEvent failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"CreateEvent failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateEvent failed: {ex.Message}", ex);
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

    }
}


