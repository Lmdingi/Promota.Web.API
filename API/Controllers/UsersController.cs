using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Interfaces;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetUserByUserId([FromQuery] string userId)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(userId))
        //        {
        //            return Problem("User not found.", statusCode: StatusCodes.Status404NotFound);
        //        }

        //        var user = await _userService.GetUserByEventIdAsync(userId);

        //        return Ok(user);
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        _logger.LogError(ex, "Business logic error in GetUserByUserId");
        //        return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        _logger.LogError(ex, "Invalid input in GetUserByUserId");
        //        return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Unexpected error in GetUserByUserId");
        //        return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
        //    }
        //}
    }
}
