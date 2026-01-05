namespace FeedB.Models
{
    public class Post
    {
        public int Id { get; set; }
        public DateTime PublishedAt { get; set; }
        public string ContentJson { get; set; } = string.Empty;
    }
}
