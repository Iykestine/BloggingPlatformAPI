using BloggingPlatformAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BloggingPlatformAPI.Data
{
    public class BloggingPlatformDbContext : DbContext
    {
        public BloggingPlatformDbContext(DbContextOptions<BloggingPlatformDbContext> options) : base(options)
        {

        }

        public virtual DbSet<BlogPost> BlogPosts { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BloggingPlatformDbContext).Assembly);
        }
    }
}
