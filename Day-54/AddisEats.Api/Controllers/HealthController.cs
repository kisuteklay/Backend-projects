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
        private readonly IPaymentProvider _paymentProvider;

        public HealthController(
            IWebHostEnvironment environment,
            IClock clock,
            IPaymentProvider paymentProvider)
        {
            _environment = environment;
            _clock = clock;
            _paymentProvider = paymentProvider;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                UtcTime = _clock.UtcNow,
                Environment = _environment.EnvironmentName,
                PaymentProvider = _paymentProvider.GetProviderName()
            });
        }
    }
}