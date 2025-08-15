using Microsoft.EntityFrameworkCore;
using MyWinFormsApp.Models; // namespace chứa các model entity

namespace MyWinFormsApp.Data
{
    public class CafeDbContext : DbContext
    {
        public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
        {
        }

        // Các DbSet đại diện cho bảng trong DB
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=LAPTOP-9IKO21L6\SQLEXPRESS;Database=QLCafe;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
