using FeedB.Models;
using Microsoft.EntityFrameworkCore;

namespace FeedB.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Author> Authors => Set<Author>();
    }
}
