using FeedB.Data;
using FeedB.DTOs;
using FeedB.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeedB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public AuthorsController(AppDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var authors = await dbContext.Authors
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Role = a.Role,
                    Avatar = a.Avatar,
                }).ToListAsync();

            return Ok(authors);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AuthorDto dto)
        {
            var author = new Author
            {
                Name = dto.Name,
                Role = dto.Role,
                Avatar = dto.Avatar,
            };

            dbContext.Authors.Add(author);
            await dbContext.SaveChangesAsync();

            dto.Id = author.Id;

            return CreatedAtAction(nameof(Get), new { id = author.Id }, dto);
        }
    }
}
