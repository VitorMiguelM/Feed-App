using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FeedB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var authors = new[]
            {
                new {  Id = 1, Name = "Vitor Miguel", Role = "Doctor", Avatar = "https://avatars.githubusercontent.com/u/38699921?v=4"}
            };

            return Ok(authors);
        }
    }
}
