using BloggingPlatformAPI.Dtos;
using BloggingPlatformAPI.Models;
using BloggingPlatformAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;

namespace BloggingPlatformAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloggingPlatformController : ControllerBase
    {
        private readonly IBloggingPlatformService _service;
        public BloggingPlatformController(IBloggingPlatformService service)
        {
            _service = service;
        }

        /// <summary>
        /// Creates a new blog post.
        /// </summary>
        /// <param name="blogPost">The blog post to create. Title, Content, and Category are required.</param>
        /// <returns>The newly created blog post.</returns>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /blogPosts
        ///     {
        ///       "title": "Why Rubber Ducks Make Better Debugging Partners",
        ///       "content": "Explaining your code to a rubber duck forces clarity, surfaces assumptions, and often reveals the bug.",
        ///       "category": "Productivity",
        ///       "tags": ["Debugging", "Rubber Duck", "Problem Solving", "Habits"]
        ///     }
        ///
        /// </remarks>
        /// <response code="201">Blog post created. Returns the created entity.</response>
        /// <response code="400">The request body failed validation (missing/invalid fields).</response>
        [HttpPost("blogPosts")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBlogPost([FromBody] BlogPostDto blogPost)
        {
            if (ModelState.IsValid)
            {
                var blog = _service.AddBlogPost(blogPost);
                return StatusCode(StatusCodes.Status201Created, blog);
            }
            return BadRequest();
        }

        /// <summary>
        /// Updates an existing blog post.
        /// </summary>
        /// <param name="blogPost">The updated blog post fields.</param>
        /// <param name="blogPostId">The id of the blog post to update. Must be greater than 0.</param>
        /// <returns>The updated blog post.</returns>
        /// <remarks>
        /// Replaces the blog post with the given id. Returns <c>404 Not Found</c> if the id does not exist.
        ///
        /// Sample request:
        ///
        ///     PUT /blogPosts/7
        ///     {
        ///       "title": "Updated Title",
        ///       "content": "Updated content.",
        ///       "category": "Technology",
        ///       "tags": ["Updated", "Tags"]
        ///     }
        ///
        /// </remarks>
        /// <response code="200">Blog post updated. Returns the updated entity.</response>
        /// <response code="400">The request body failed validation.</response>
        /// <response code="404">No blog post exists with the specified id.</response>
        [HttpPut("{blogPostId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateBlogPost([FromBody] BlogPostDto blogPost, int blogPostId)
        {
            // ModelState already validated by [ApiController] — no manual check needed
            var updated = await _service.UpdateBlogPost(blogPostId, blogPost);
            if (updated is null)
                return NotFound();

            return Ok(updated);
        }

        /// <summary>
        /// Deletes an existing blog post.
        /// </summary>
        /// <param name="blogPostId">The id of the blog post to delete. Must be greater than 0.</param>
        /// <returns>No content when nothing was deleted; OK on successful deletion.</returns>
        /// <remarks>
        /// Sample request:
        ///
        ///     DELETE /blogPosts/7
        ///
        /// </remarks>
        /// <response code="404">No matching blog post was found (affected rows == 0).</response>
        /// <response code="204">The blog post was deleted successfully.</response>
        [HttpDelete("{blogPostId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteBlogPost(int blogPostId)
        {
            var affected = _service.DeleteBlogPost(blogPostId);
            if (affected == 0)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Retrieves all blog posts, optionally filtered by a search term.
        /// </summary>
        /// <param name="term">
        /// Optional search term. Performs a case-insensitive wildcard (contains) match against
        /// the Title, Content, and Category fields. Must be 100 characters or fewer.
        /// Omit to return all blog posts.
        /// </param>
        /// <returns>A list of matching blog posts.</returns>
        /// <remarks>
        /// When <paramref name="term"/> is omitted or empty, every blog post is returned.
        /// When supplied, only posts containing the term in their title, content, or category
        /// are returned. An empty list is returned if nothing matches.
        ///
        /// Sample requests:
        ///
        ///     GET /blogPosts
        ///     GET /blogPosts?term=tech
        ///
        /// </remarks>
        /// <response code="200">Returns the list of matching blog posts (empty list if none match).</response>
        /// <response code="400">The search term exceeds 100 characters.</response>
        [HttpGet("blogPosts")]
        [ProducesResponseType(typeof(IEnumerable<BlogPostDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBlogPosts([FromQuery] string? term)
        {
            if (term?.Length > 100)
                return BadRequest("Search term must be 100 characters or fewer.");

            var blogs = await _service.GetBlogPosts(term);
            return Ok(blogs);
        }

        /// <summary>
        /// Retrieves a single blog post by its id.
        /// </summary>
        /// <param name="blogPostId">The id of the blog post. Must be greater than 0.</param>
        /// <returns>The requested blog post.</returns>
        /// <remarks>
        /// Returns <c>404 Not Found</c> if no blog post exists with the specified id.
        ///
        /// Sample request:
        ///
        ///     GET /blogPosts/7
        ///
        /// </remarks>
        /// <response code="200">Returns the requested blog post.</response>
        /// <response code="404">No blog post exists with the specified id.</response>
        [HttpGet("{blogPostId:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBlogPost(int blogPostId)
        {
            var blog = _service.GetBlogPostById(blogPostId);

            if (blog is null)
                return NotFound();

            return Ok(blog);
        }
    }
}
