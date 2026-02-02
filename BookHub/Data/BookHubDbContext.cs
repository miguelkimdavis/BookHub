using BookHub.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHub.Data
{
    public class BookHubDbContext : DbContext
    {
        public BookHubDbContext(DbContextOptions<BookHubDbContext> options) : base (options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }
    }
}
