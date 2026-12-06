using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PaymentController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("get-payments")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<PaymentDTO>), 200)]
        public IActionResult GetPayments()
        {
            var provider = new PaymentProvider(_db);
            return Ok(provider.GetPayments());
        }

        [HttpGet("get-payment/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(PaymentDTO), 200)]
        public IActionResult GetPayment(int id)
        {
            var provider = new PaymentProvider(_db);
            var payment = provider.GetPayment(id);
            if (payment == null)
            {
                return NotFound("Payment does not exist");
            }

            return Ok(payment);
        }

        [HttpPost("create-payment")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Payment), 200)]
        public IActionResult CreatePayment([FromBody] PaymentWithSlot model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new PaymentProvider(_db);
            return Ok(provider.CreatePayment(model));
        }
    }
}
