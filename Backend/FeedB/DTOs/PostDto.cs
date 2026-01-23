using Microsoft.Identity.Client;

namespace FeedB.DTOs
{
    public class PostDto
    {
        public int Id { get; set; }
        public DateTime PublishedAt { get; set; }
        public List<ContentDto> Content { get; set; } = [];
        public int AuthorId { get; set; }
        public AuthorDto Author { get; set; } = null!;
    }
}
