using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("get-all-users")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<object>), 200)]
        public IActionResult GetAllUsers()
        {
            var provider = new UsersProvider(_userManager);
            return Ok(provider.GetAllUsers());
        }
    }
}
