using BloggingPlatformAPI.Data;
using BloggingPlatformAPI.Dtos;
using BloggingPlatformAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BloggingPlatformAPI.Repositories
{
    public class BloggingPlatformRepository : IBloggingPlatformRepository
    {
        private readonly BloggingPlatformDbContext _context;

        public BloggingPlatformRepository(BloggingPlatformDbContext context)
        {
            _context = context;
        }
        public BlogPost AddBlogPost(BlogPostDto blogPost)
        {
            var blog = new BlogPost
            {
                Category = blogPost.Category,
                Content = blogPost.Content,
                CreatedAt = DateTime.Now,
                Tags = blogPost.Tags,
                Title = blogPost.Title,
            };

            _context.BlogPosts.Add(blog);
            _context.SaveChangesAsync();
            return blog;
        }

        public async Task<BlogPost> UpdateBlogPost(int blogPostId, BlogPostDto blogPost)
        {
            var blog = await _context.BlogPosts.FindAsync(blogPostId);
            if (blog is null)
                return null;   // caller returns 404

            blog.Title = blogPost.Title;
            blog.Content = blogPost.Content;
            blog.Category = blogPost.Category;
            blog.Tags = blogPost.Tags;
            blog.UpdatedAt = DateTime.UtcNow;   // NOT CreatedAt

            await _context.SaveChangesAsync();  // awaited!
            return blog;
        }

        public int DeleteBlogPost(int blogPostId)
        {
            var blog = _context.BlogPosts.FirstOrDefault(c => c.Id == blogPostId);
            if (blog is null)
                return 0;
            
            _context.BlogPosts.Remove(blog);
            return _context.SaveChanges();
        }

        public async Task<BlogPost> GetBlogPostById(int blogPostId)
        {
            var blog = await _context.BlogPosts.FirstOrDefaultAsync(b => b.Id == blogPostId);
            if (blog is null)
                return null;
            return blog;
        }

        public async Task<List<BlogPost>> GetBlogPosts(string? term)
        {
            var query = _context.BlogPosts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = $"%{term.Trim()}%";

                query = query.Where(p =>
                    EF.Functions.Like(p.Title, pattern) ||
                    EF.Functions.Like(p.Content, pattern) ||
                    EF.Functions.Like(p.Category, pattern));
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new BlogPost
                {
                    Id = p.Id,
                    Title = p.Title,
                    Content = p.Content,
                    Category = p.Category,
                    Tags = p.Tags
                })
                .ToListAsync();
            //return await _context.BlogPosts
            //    .AsNoTracking()
            //    .ToListAsync();
        }
    }
}
