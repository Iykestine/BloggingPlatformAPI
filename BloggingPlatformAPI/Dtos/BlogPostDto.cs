using System.ComponentModel.DataAnnotations;

namespace BloggingPlatformAPI.Dtos
{
    public class BlogPostDto
    {
        //public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        [Required]
        [StringLength(200)]
        public string Content { get; set; }
        [Required]
        [StringLength(19)]
        public string Category { get; set; }
        [Required]
        public List<string> Tags { get; set; }
        //public DateTime CreatedAt { get; set; }
        //public DateTime UpdatedAt { get; set; }
    }
}
