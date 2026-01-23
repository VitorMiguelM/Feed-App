using FeedB.DTOs;
using FeedB.Models;

namespace FeedB.Mappings
{
    public class AuthorMapper
    {
        public static AuthorDto ToDto(Author author)
        {
            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Role = author.Role,
                Avatar = author.Avatar,
            };
        }
    }
}
