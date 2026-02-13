using Microsoft.EntityFrameworkCore;

namespace RandonQuoteApi1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Quote> Quotes { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}