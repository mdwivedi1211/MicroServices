using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }

        public DbSet<Orders> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Orders>().HasData(
                new Orders
                {
                    Id = 1,
                    ProductId = 1,
                    CustomerName = "Rahul Sharma",
                    CustomerEmail = "rahul@gmail.com",
                    Quantity = 2,
                    TotalAmount = 150000,
                    OrderStatus = "Completed",
                    OrderDate = new DateTime(2026, 1, 1),
                    IsActive = true
                },
                new Orders
                {
                    Id = 2,
                    ProductId = 2,
                    CustomerName = "Amit Verma",
                    CustomerEmail = "amit@gmail.com",
                    Quantity = 3,
                    TotalAmount = 3600,
                    OrderStatus = "Pending",
                    OrderDate = new DateTime(2026, 1, 2),
                    IsActive = true
                },
                new Orders
                {
                    Id = 3,
                    ProductId = 3,
                    CustomerName = "Priya Singh",
                    CustomerEmail = "priya@gmail.com",
                    Quantity = 1,
                    TotalAmount = 3500,
                    OrderStatus = "Processing",
                    OrderDate = new DateTime(2026, 1, 3),
                    IsActive = true
                },
                new Orders
                {
                    Id = 4,
                    ProductId = 4,
                    CustomerName = "Vikas Gupta",
                    CustomerEmail = "vikas@gmail.com",
                    Quantity = 2,
                    TotalAmount = 30000,
                    OrderStatus = "Cancelled",
                    OrderDate = new DateTime(2026, 1, 4),
                    IsActive = false
                },
                new Orders
                {
                    Id = 5,
                    ProductId = 5,
                    CustomerName = "Neha Patel",
                    CustomerEmail = "neha@gmail.com",
                    Quantity = 2,
                    TotalAmount = 10000,
                    OrderStatus = "Pending",
                    OrderDate = new DateTime(2026, 1, 5),
                    IsActive = true
                }
            );
        }
    }
}
