using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.Models;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TeamController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost("create-team-member")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Team), 200)]
        public IActionResult CreateTeamMember([FromForm] Team teamModel, IFormFile image)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new TeamProvider(_db);
            return Ok(provider.CreateTeamMember(teamModel, image));
        }

        [HttpGet("get-team-members")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<Team>), 200)]
        public IActionResult GetTeamMembers()
        {
            var provider = new TeamProvider(_db);
            return Ok(provider.GetTeamMembers());
        }

        [HttpGet("get-team-member/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Team), 200)]
        public IActionResult GetTeamMember(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TeamProvider(_db);
            var member = provider.GetTeamMember(id);
            if (member == null)
            {
                return NotFound("User does not exist");
            }

            return Ok(member);
        }

        [HttpPut("update-team-member/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Team), 200)]
        public IActionResult UpdateTeamMember(int id, [FromForm] Team teamModel, IFormFile? image)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TeamProvider(_db);
            var member = provider.UpdateTeamMember(id, teamModel, image);
            if (member == null)
            {
                return NotFound("Member not found");
            }

            return Ok(member);
        }

        [HttpDelete("delete-team-member/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult DeleteTeamMember(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new TeamProvider(_db);
            if (!provider.DeleteTeamMember(id))
            {
                return NotFound("User does not exist");
            }

            return Ok(new { Message = true });
        }
    }
}
