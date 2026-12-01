using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "High performance laptop for work and gaming",
                    Price = 75000,
                    Quantity = 10,
                    Category = "Electronics",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 1)
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Mouse",
                    Description = "Ergonomic wireless mouse with USB receiver",
                    Price = 1200,
                    Quantity = 50,
                    Category = "Accessories",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 2)
                },
                new Product
                {
                    Id = 3,
                    Name = "Mechanical Keyboard",
                    Description = "Mechanical keyboard with RGB lighting",
                    Price = 3500,
                    Quantity = 25,
                    Category = "Accessories",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 3)
                },
                new Product
                {
                    Id = 4,
                    Name = "Monitor",
                    Description = "27-inch Full HD IPS monitor",
                    Price = 15000,
                    Quantity = 15,
                    Category = "Electronics",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 1, 4)
                },
                new Product
                {
                    Id = 5,
                    Name = "Headphones",
                    Description = "Wireless over-ear headphones with noise cancellation",
                    Price = 5000,
                    Quantity = 30,
                    Category = "Audio",
                    IsActive = false,
                    CreatedDate = new DateTime(2026, 1, 5)
                }
            );
        }
    }
}
