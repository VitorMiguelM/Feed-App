using FeedB.Data;
using FeedB.DTOs;
using FeedB.Enums;
using FeedB.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace FeedB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly JsonSerializerOptions jsonOptions;
        public PostsController(AppDbContext context, IOptions<JsonOptions> jOptions)
        {
            dbContext = context;
            jsonOptions = jOptions.Value.JsonSerializerOptions;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var posts = await dbContext.Posts
                .Include(p => p.Author)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    PublishedAt = p.PublishedAt,
                    AuthorId = p.AuthorId,
                    Author = new AuthorDto
                    {
                        Id = p.Author.Id,
                        Name = p.Author.Name,
                        Role = p.Author.Role,
                        Avatar = p.Author.Avatar
                    },
                    Content = JsonSerializer.Deserialize<List<ContentDto>>(p.ContentJson, jsonOptions)!
                }).ToListAsync();

            return Ok(posts);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostDto dto)
        {
            var authorExists = await dbContext.Authors.AnyAsync(a => a.Id == dto.Author.Id);

            if (!authorExists)
                return BadRequest("Author not found");

            var post = new Post
            {
                PublishedAt = dto.PublishedAt,
                AuthorId = dto.AuthorId,
                ContentJson = JsonSerializer.Serialize(dto.Content)
            };

            dbContext.Posts.Add(post);
            await dbContext.SaveChangesAsync();

            dto.Id = post.Id;

            return CreatedAtAction(nameof(Get), new { id = post.Id }, dto);
        }
    }
}
