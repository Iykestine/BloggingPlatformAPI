using BloggingPlatformAPI.Dtos;
using BloggingPlatformAPI.Models;
using BloggingPlatformAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BloggingPlatformAPI.Services
{
    public class BloggingPlatfromService : IBloggingPlatformService
    {
        private readonly IBloggingPlatformRepository _repository;
        private readonly ILogger<BloggingPlatfromService> _logger;
        public BloggingPlatfromService(IBloggingPlatformRepository repository, ILogger<BloggingPlatfromService> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        public BlogPost AddBlogPost(BlogPostDto blogPost)
        {
            try
            {
                var blog = _repository.AddBlogPost(blogPost);
                return blog;
            }
            catch (Exception e)
            {
                _logger.LogError($"ERROR:: {e.Message} \n\n - StackTrace:: {e.StackTrace}");
                throw;
            }
        }

        public async Task<BlogPost> UpdateBlogPost(int blogPostId, BlogPostDto blogPost)
        {
            try
            {
                var blog = await _repository.UpdateBlogPost(blogPostId, blogPost);

                return blog;
            }
            catch (Exception e)
            {
                _logger.LogError($"ERROR:: {e.Message} \n\n - StackTrace:: {e.StackTrace}");
                throw;
            }
        }

        public int DeleteBlogPost(int blogPostId)
        {
            try
            {
                var blog = _repository.DeleteBlogPost(blogPostId);

                return blog;
            }
            catch (Exception e)
            {
                _logger.LogError($"ERROR:: {e.Message} \n\n - StackTrace:: {e.StackTrace}");
                throw;
            }
        }

        public async Task<BlogPost> GetBlogPostById(int blogPostId)
        {
            try
            {
                var blog = await _repository.GetBlogPostById(blogPostId);

                return blog;
            }
            catch (Exception e)
            {
                _logger.LogError($"ERROR:: {e.Message} \n\n - StackTrace:: {e.StackTrace}");
                throw;
            }
        }

        public async Task<List<BlogPost>> GetBlogPosts(string? term)
        {
            try
            {
                var blog = await _repository.GetBlogPosts(term);

                return blog;
            }
            catch (Exception e)
            {
                _logger.LogError($"ERROR:: {e.Message} \n\n - StackTrace:: {e.StackTrace}");
                throw;
            }
        }
    }
}
