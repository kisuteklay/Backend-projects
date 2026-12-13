using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IClock _clock;
        private readonly IPaymentProvider _paymentProvider;
        private readonly DeliveryOptions _deliveryOptions;

        public HealthController(
            IWebHostEnvironment environment,
            IClock clock,
            IPaymentProvider paymentProvider,
            IOptions<DeliveryOptions> options)
        {
            _environment = environment;
            _clock = clock;
            _paymentProvider = paymentProvider;
            _deliveryOptions = options.Value;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                UtcTime = _clock.UtcNow,
                Environment = _environment.EnvironmentName,
                PaymentProvider = _paymentProvider.GetProviderName(),
                FreeAboveEtb = _deliveryOptions.FreeAboveEtb,
                DefaultFeeEtb = _deliveryOptions.DefaultFeeEtb
            });
        }
    }
}