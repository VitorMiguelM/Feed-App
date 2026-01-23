namespace FeedB.DTOs
{
    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Avatar {  get; set; } = string.Empty;

        //public ICollection<PostDto> Posts { get; set; } = new List<PostDto>();
    }
}
