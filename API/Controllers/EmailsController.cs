using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Interfaces;
using Services.Models;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailsController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<EmailsController> _logger;

        public EmailsController(IEmailService emailService, ILogger<EmailsController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        //[Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateEmailTemplate([FromBody] EmailModel emailModel)
        {
            try
            {
                var isCreated = await _emailService.CreateEmailTemplateAsync(emailModel);
                if (!isCreated)
                {
                    return Problem("Email Template not created.", statusCode: StatusCodes.Status401Unauthorized);
                }

                return Ok(isCreated);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in CreateEmailTemplate");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid input in CreateEmailTemplate");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in CreateEmailTemplate");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        //[Authorize]
        [HttpGet]
        public async Task<IActionResult> GetEmailTemplate()
        {
            try
            {
                var emailTemplates = await _emailService.GetEmailTemplateAsync();

                return Ok(emailTemplates);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetEmailTemplate");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetEmailTemplate");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        //[Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmailTemplateById(string id)
        {
            try
            {
                var emailTemplates = await _emailService.GetEmailTemplateByIdAsync(id);

                return Ok(emailTemplates);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Business logic error in GetEmailTemplateById");
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetEmailTemplateById");
                return Problem("An unexpected error occurred. Please contact support.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
