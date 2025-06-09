using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Dtos;
using Services.Interfaces;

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
                var identityResult = await _authService.LoginAsync(loginDto);

                if (identityResult != null)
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
    }
}
