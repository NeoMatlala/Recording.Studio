using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RR.API.DTOs;
using RR.API.Providers;
using Stripe;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(IConfiguration configuration, UserManager<IdentityUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        [HttpGet("products")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(StripeList<Product>), 200)]
        public IActionResult GetProducts()
        {
            var provider = new CheckoutProvider(_configuration, _userManager);
            return Ok(provider.GetProducts());
        }

        [HttpPost("create-checkout-session")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CheckoutSessionDTO model)
        {
            var provider = new CheckoutProvider(_configuration, _userManager);
            try
            {
                var session = await provider.CreateCheckoutSession(model);
                return Ok(new { sessionId = session.Id });
            }
            catch (StripeException exception)
            {
                return BadRequest(new { ErrorMessage = exception.StripeError.Message });
            }
        }
    }
}
