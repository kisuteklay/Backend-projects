using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IClock _clock;

        public HealthController(IWebHostEnvironment environment, IClock clock)
        {
            _environment = environment;
            _clock = clock;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                UtcTime = _clock.UtcNow,
                Environment = _environment.EnvironmentName
            });
        }
    }
}