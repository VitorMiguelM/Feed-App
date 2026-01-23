using FeedB.DTOs;
using FeedB.Models;
using System.Text.Json;

namespace FeedB.Mappings
{
    public static class PostMapper
    {
        public static PostDto ToDto(Post post)
        {
            return new PostDto
            {
                Id = post.Id,
                PublishedAt = post.PublishedAt,
                Content = JsonSerializer.Deserialize<List<ContentDto>>(post.ContentJson)!,
                AuthorId = post.AuthorId,
            };
        }
    }
}
