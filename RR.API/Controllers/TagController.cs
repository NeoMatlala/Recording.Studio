using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TagController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("get-tags")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<object>), 200)]
        public IActionResult GetTags()
        {
            var provider = new TagProvider(_db);
            return Ok(provider.GetTags());
        }

        [HttpGet("get-tag/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult GetTag(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TagProvider(_db);
            var tag = provider.GetTag(id);
            if (tag == null)
            {
                return NotFound("Tag not found");
            }

            return Ok(tag);
        }

        [HttpPost("create-tag")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(RR.API.Models.Tag), 200)]
        public IActionResult CreateTag([FromBody] CreateTagDTO createTagDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new TagProvider(_db);
            return Ok(provider.CreateTag(createTagDTO));
        }

        [HttpPut("update-tag/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(RR.API.Models.Tag), 200)]
        public IActionResult UpdateTag(int id, [FromBody] CreateTagDTO updateTagDTO)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TagProvider(_db);
            var tag = provider.UpdateTag(id, updateTagDTO);
            if (tag == null)
            {
                return NotFound("Tag not found");
            }

            return Ok(tag);
        }

        [HttpDelete("delete-tag/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(RR.API.Models.Tag), 200)]
        public IActionResult DeleteTag(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TagProvider(_db);
            var tag = provider.DeleteTag(id);
            if (tag == null)
            {
                return NotFound("Tag not found");
            }

            return Ok(tag);
        }
    }
}
