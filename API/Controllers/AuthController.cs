using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Dtos;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // props

        // fields
        private readonly IAuthService _authService;

        // ctors
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // methods
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerDto)
        {
            try
            {
                var identityResult = await _authService.CreateAsync(registerDto);

                if (identityResult.Succeeded)
                {
                    return Ok(identityResult);
                }

                return BadRequest(identityResult);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            try
            {
                var loginResponseDto = await _authService.LoginAsync(loginDto);

                if (!loginResponseDto.IsValidUser)
                {
                    return BadRequest("User is not found!");
                }

                if (!loginResponseDto.IsValidPassword)
                {
                    return BadRequest("Wrong password!");
                }

                return Ok(loginResponseDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("Refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                var refreshToken = Request.Cookies["refreshtoken"];
                

                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return BadRequest();
                }

                var loginResponseDto = await _authService.RefreshTokenAsync(refreshToken);

                if (!loginResponseDto.IsValidToken)
                {
                    return BadRequest("Token is not valid!");
                }

                return Ok(loginResponseDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var refreshToken = Request.Cookies["refreshtoken"];


                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return BadRequest();
                }

                /*var loginResponseDto =*/ await _authService.LogoutAsync(refreshToken);

                //if (!loginResponseDto.IsValidToken)
                //{
                //    return BadRequest("Token is not valid!");
                //}

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
