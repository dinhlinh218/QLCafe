using Microsoft.EntityFrameworkCore;

namespace MyWinFormsApp.Data
{
    // Optional EF Core context (packages are commented in .csproj)
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // public DbSet<Product> Products => Set<Product>();
    }
}
