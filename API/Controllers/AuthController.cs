using API.Dtos;
using API.Dtoss;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models;
using Services.Utils;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, IUserService userService, IEmailService emailService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _userService = userService;
            _emailService = emailService;
            _logger = logger;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerDto)
        {
            try
            {
                // register user
                var identityUser = new IdentityUser
                {
                    UserName = registerDto.UserName,
                    Email = registerDto.Email,
                };

                await _authService.RegisterAsync(identityUser, registerDto.Password);

                // add event_db reference

                bool isAdded = await _userService.AddUserByEmailAsync(registerDto.Email);

                // email confirmation
                var confirmationUrl = await _authService.CreateEmailConfirmationTokenAsync(registerDto.Email, Request);

                var email = new Email
                {
                    To = registerDto.Email,
                    Subject = "Confirm your email",
                    Body = $"Please confirm your account by clicking this link: <a href=\"{confirmationUrl}\">link</a>"
                };

                await _emailService.SendEmailAsync(email);

                return Ok(confirmationUrl);
             
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Register logic error in Register");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register logic error in Register");
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpGet("confirmemail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            try
            {
                var isConfirmed = await _authService.ConfirmEmailAsync(userId, token);

                if (!isConfirmed)
                {
                    return Problem(detail: "Email Confirmation Failed", statusCode: StatusCodes.Status400BadRequest);
                }

                return Ok("Email confirmed successfully.");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Email Confirmation logic error in confirmemail");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email Confirmation logic error in confirmemail");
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

                var accessToken = await _authService.LoginAsync(loginDto.Identifier, loginDto.Password);
                var refreshToken = await _authService.GenerateRefreshToken(loginDto.Identifier);

                return Ok(new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Login logic error in Login");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Login logic error in Login");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login logic error in Login");
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var refreshToken = Request.Cookies["refreshtoken"];
                var isLogedout = await _authService.LogoutAsync(refreshToken);

                return Ok(isLogedout);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Logout logic error in Logout");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout logic error in Logout");
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpPost]
        [Route("Refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                var refreshToken = Request.Cookies["refreshtoken"];

                var refreshTokenModel = AesEncryptionHelper.Decrypt<RefreshTokenModel>(refreshToken);

                if (refreshTokenModel.ExpiresAt < DateTime.Now)
                {
                    refreshToken = await _authService.GenerateRefreshToken(refreshTokenModel.IdentityUserId);
                }

                var accessToken = await _authService.RefreshJwtTokenAsync(refreshTokenModel);


                return Ok(new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Refresh logic error in Refresh");
                _logger.LogError($"Refresh Failed: {ex.Message}", ex);
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Refresh logic error in Refresh");
                return Problem(
                    detail: "Please contact support if the problem persists.",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }
}
