using Microsoft.EntityFrameworkCore;
using ClassicModelsAPI.Models;

namespace ClassicModelsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Office> Offices { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductLine> ProductLines { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderDetail>()
                .HasKey(o => new { o.OrderNumber, o.ProductCode });

            modelBuilder.Entity<Payment>()
                .HasKey(p => new { p.CustomerNumber, p.CheckNumber });

            modelBuilder.Entity<ProductLine>()
                .Property(p => p.ProductLineName)
                .HasColumnName("productLine");
        }
    }
}