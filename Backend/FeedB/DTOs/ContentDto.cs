using FeedB.Enums;

namespace FeedB.DTOs
{
    public class ContentDto
    {
        public ContentType Type { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
