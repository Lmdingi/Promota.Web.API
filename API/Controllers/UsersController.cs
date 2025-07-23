using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Interfaces;
using Services.Models;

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

        [HttpGet]
        public async Task<IActionResult> GetUserProfileByUserIdAsync([FromQuery] string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return Problem("User profile not found.", statusCode: StatusCodes.Status404NotFound);
                }

                var profile = await _userService.GetUserProfileByUserIdAsync(userId);

                return Ok(profile);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetUserByUserId");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid input in GetUserByUserId");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetUserByUserId");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UserModel userModel)
        {
            try
            {
                var userId = await _userService.UpdateUserProfileAsync(userModel);

                return Ok(userId);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in UpdateUserProfile");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid input in UpdateUserProfile");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateUserProfile");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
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
