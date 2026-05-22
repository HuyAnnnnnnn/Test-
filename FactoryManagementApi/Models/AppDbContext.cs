using Microsoft.EntityFrameworkCore;

namespace FactoryManagementApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        // ĐĂNG KÝ BẢNG GHI NHẬT KÝ VẬN HÀNH
        public DbSet<InventoryLog> InventoryLogs { get; set; }
    }
}