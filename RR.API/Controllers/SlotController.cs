using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.Models;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlotController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public SlotController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("get-slots")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<Slot>), 200)]
        public IActionResult GetSlots()
        {
            var provider = new SlotProvider(_db);
            return Ok(provider.GetSlots());
        }

        [HttpGet("get-slot/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Slot), 200)]
        public IActionResult GetSlot(int id)
        {
            var provider = new SlotProvider(_db);
            var slot = provider.GetSlot(id);
            if (slot == null)
            {
                return NotFound();
            }

            return Ok(slot);
        }

        [HttpPost("create-slot")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<Slot>), 200)]
        public IActionResult CreateSlot([FromBody] Slot model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Some fields are invalid");
            }

            var provider = new SlotProvider(_db);
            return Ok(provider.CreateSlot(model));
        }

        [HttpPost("update-slot/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Slot), 200)]
        public IActionResult UpdateSlot(int id, [FromBody] Slot model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Some fields are invalid");
            }

            var provider = new SlotProvider(_db);
            var slot = provider.UpdateSlot(id, model);
            if (slot == null)
            {
                return NotFound("Slot not found");
            }

            return Ok(slot);
        }

        [HttpDelete("delete-slot/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<Slot>), 200)]
        public IActionResult DeleteSlot(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid");
            }

            var provider = new SlotProvider(_db);
            var slots = provider.DeleteSlot(id);
            if (slots == null)
            {
                return NotFound("Slot not found");
            }

            return Ok(slots);
        }
    }
}
