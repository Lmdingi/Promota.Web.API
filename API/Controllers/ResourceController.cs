using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        // props

        // fields

        // ctors

        // methods
        [Authorize]
        [HttpGet]
        [Route("Verify")]
        public IActionResult Verify()
        {
            return Ok("You are verified.");
        }
    }
}
