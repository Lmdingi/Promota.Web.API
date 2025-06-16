using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Dtos;
using System.ComponentModel.DataAnnotations;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // props

        // fields
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        // ctors
        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        // methods
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerDto)
        {
            try
            {
                var identityResult = await _authService.RegisterAsync(registerDto); 
                return Ok(identityResult);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError($"Register failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Register failed: {ex.Message}", ex);
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            try
            {
                var loginResponseDto = await _authService.LoginAsync(loginDto);

                return Ok(loginResponseDto);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError($"Login failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError($"Login failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login failed: {ex.Message}", ex);
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        //[HttpPost]
        //[Route("Logout")]
        //public async Task<IActionResult> Logout()
        //{
        //    try
        //    {
        //        var refreshToken = Request.Cookies["refreshtoken"];


        //        if (string.IsNullOrWhiteSpace(refreshToken))
        //        {
        //            return BadRequest();
        //        }

        //        /*var loginResponseDto =*/
        //        await _authService.LogoutAsync(refreshToken);

        //        //if (!loginResponseDto.IsValidToken)
        //        //{
        //        //    return BadRequest("Token is not valid!");
        //        //}

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Logout failed: {ex.Message}", ex);
        //        return Problem(
        //            detail: "Please contact support if the problem persists.",
        //            statusCode: StatusCodes.Status500InternalServerError
        //        );
        //    }
        //}

        //[HttpPost]
        //[Route("Refresh")]
        //public async Task<IActionResult> RefreshToken()
        //{
        //    try
        //    {
        //        var refreshToken = Request.Cookies["refreshtoken"];


        //        if (string.IsNullOrWhiteSpace(refreshToken))
        //        {
        //            return BadRequest();
        //        }

        //        var loginResponseDto = await _authService.RefreshTokenAsync(refreshToken);

        //        if (!loginResponseDto.IsValidToken)
        //        {
        //            return BadRequest("Token is not valid!");
        //        }

        //        return Ok(loginResponseDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}
    }
}
