using BloggingPlatformAPI.Dtos;
using BloggingPlatformAPI.Models;

namespace BloggingPlatformAPI.Repositories
{
    public interface IBloggingPlatformRepository
    {
        public BlogPost AddBlogPost(BlogPostDto blogPost);
        public Task<BlogPost> UpdateBlogPost(int blogPostId, BlogPostDto blogPost);
        public int DeleteBlogPost(int blogPostId);
        public Task<BlogPost> GetBlogPostById(int blogPostId);
        public Task<List<BlogPost>> GetBlogPosts(string? term);
    }
}
