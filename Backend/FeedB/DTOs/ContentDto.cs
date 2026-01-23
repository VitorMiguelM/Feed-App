using FeedB.Enums;

namespace FeedB.DTOs
{
    public class ContentDto
    {
        public ContentType Type { get; set; }
        public string Text { get; set; } = string.Empty;

        public string? Url { get; set; }
    }
}
