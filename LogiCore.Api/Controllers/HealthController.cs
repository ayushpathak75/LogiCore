using Microsoft.AspNetCore.Mvc;

namespace LogiCore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new
            {
                status = "OK",
                app = "LogiCore API",
                time = DateTime.UtcNow
            });
        }
    }
}
