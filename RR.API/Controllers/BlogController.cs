using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;
using RR.API.Providers;

namespace RR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public BlogController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>Retrieves all blog posts and their associated tags.</summary>
        [HttpGet("get-blog-posts")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(List<Blogs>), 200)]
        public async Task<IActionResult> GetBlogPosts()
        {
            var provider = new BlogProvider(_db);
            return Ok(await provider.GetBlogPostsAsync());
        }

        /// <summary>Retrieves a blog post and its associated tags.</summary>
        [HttpGet("get-blog-post/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Blogs), 200)]
        public async Task<IActionResult> GetBlogPost(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new BlogProvider(_db);
            var post = await provider.GetBlogPostAsync(id);

            if (post == null)
            {
                return NotFound("Blog Post not found");
            }

            return Ok(post);
        }

        /// <summary>Creates a blog post with its supplied tags and optional image.</summary>
        [HttpPost("create-blog-post")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Blog), 200)]
        public async Task<IActionResult> CreatePost([FromForm] CreateBlogPostDto model, IFormFile? image)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provider = new BlogProvider(_db);
            var post = await provider.CreatePostAsync(model, image);
            return Ok(post);
        }

        /// <summary>Updates a blog post and, when supplied, replaces its tags and image.</summary>
        [HttpPut("update-blog-post/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Blog), 200)]
        public async Task<IActionResult> UpdateBlogPost(int id, [FromForm] CreateBlogPostDto model, IFormFile? image)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new BlogProvider(_db);
            var post = await provider.UpdateBlogPostAsync(id, model, image);

            if (post == null)
            {
                return NotFound("Post does not exist");
            }

            return Ok(post);
        }

        /// <summary>Deletes a blog post.</summary>
        [HttpDelete("delete-blog-post/{id}")]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        [ProducesResponseType(typeof(Blog), 200)]
        public async Task<IActionResult> DeletePost(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }

            var provider = new BlogProvider(_db);
            var post = await provider.DeletePostAsync(id);

            if (post == null)
            {
                return NotFound("Post does not exist");
            }

            return Ok(post);
        }
    }
}
