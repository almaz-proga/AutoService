using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace AutoService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { status = "ok", time = DateTime.UtcNow });

        }
    }
}
