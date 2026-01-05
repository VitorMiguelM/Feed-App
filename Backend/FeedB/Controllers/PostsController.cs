using FeedB.DTOs;
using FeedB.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FeedB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var posts = new List<PostDto>
            {
                new()
                {
                    Id = 1,
                    PublishedAt = DateTime.Now,
                    Content =
                    [
                        new() { Type = ContentType.Paragraph, Content = "Avocados 🥑 are rich in magnesium and potassium, nutrients that are especially important for pregnant women.🤰🏻"},
                        new() { Type = ContentType.Paragraph, Content = "Eating more potassium-rich foods like avocados can help reduce the risk of gestational hypertension."},
                        new() { Type = ContentType.Paragraph, Content = "Accordingly, consuming half an avocado has provided pregnant women with about 485 mg of potassium."},
                        new() { Type = ContentType.Link, Content = "avocado.benefits.com"}
                    ]
                },

                new()
                {
                    Id = 2,
                    PublishedAt = DateTime.Now,
                    Content =
                    [
                        new() { Type = ContentType.Paragraph, Content = "Pineapple is a good source of source of antioxidants, vitamins, and enzymes like bromelain.🍍"},
                        new() { Type = ContentType.Paragraph, Content = "It can help with digestion, reduce inflammation, and potentially aid in healing and immune support"},
                        new() { Type = ContentType.Link, Content = "lookatpineapple.com"}
                    ]
                }
            };

            return Ok(posts);
        }
    }
}
