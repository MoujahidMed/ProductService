using Microsoft.EntityFrameworkCore;
using ProductService.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
// using System.Reflection.Emit; // Cette ligne n'est pas nécessaire et peut être supprimée

namespace ProductService.Data;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Données initiales (Seeding) pour tester
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "iPhone 15", Description = "Apple Smartphone", Price = 999, StockQuantity = 10, ImageUrl = "iphone.jpg" },
            new Product { Id = 2, Name = "Samsung S24", Description = "Android Smartphone", Price = 899, StockQuantity = 15, ImageUrl = "samsung.jpg" },
            new Product { Id = 3, Name = "Casque Sony", Description = "Noise Cancelling", Price = 299, StockQuantity = 50, ImageUrl = "sony.jpg" }
        );
    }
}