using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public BookingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("get-all-bookings")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<BookingDTO>), 200)]
        public IActionResult GetBookings()
        {
            var provider = new BookingProvider(_db);
            return Ok(provider.GetBookings());
        }

        [HttpGet("get-booking/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(BookingDTO), 200)]
        public IActionResult GetBooking(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid Id");
            }

            var provider = new BookingProvider(_db);
            var booking = provider.GetBooking(id);
            if (booking == null)
            {
                return BadRequest("Booking not found");
            }

            return Ok(booking);
        }

        [HttpPost("update-booking/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Booking), 200)]
        public IActionResult UpdateBooking(int id, [FromBody] BookingWithSlotsModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new BookingProvider(_db);
            var booking = provider.UpdateBooking(id, model);
            if (booking == null)
            {
                return BadRequest("Booking not found");
            }

            return Ok(booking);
        }

        [HttpGet("get-bookings-for-Id/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<BookingDTO>), 200)]
        public IActionResult GetBookingsForId(string id)
        {
            var provider = new BookingProvider(_db);
            return Ok(provider.GetBookingsForUser(id));
        }

        [HttpDelete("delete-booking/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Booking), 200)]
        public IActionResult DeleteBooking(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid Id");
            }

            var provider = new BookingProvider(_db);
            var booking = provider.DeleteBooking(id);
            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            return Ok(booking);
        }

        [HttpPost("create-booking")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Booking), 200)]
        public IActionResult CreateBooking([FromBody] BookingWithSlotsModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new BookingProvider(_db);
            return Ok(provider.CreateBooking(model));
        }
    }
}
