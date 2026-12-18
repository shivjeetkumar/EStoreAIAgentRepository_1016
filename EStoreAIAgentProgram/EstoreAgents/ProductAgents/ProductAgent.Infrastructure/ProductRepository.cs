using Microsoft.EntityFrameworkCore;
using ProductAgent.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Infrastructure
{
    public class ProductRepository : DbContext
    {

        public ProductRepository(DbContextOptions<ProductRepository> options) : base(options)
        {
        }

        public DbSet<ProductModel> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductModel>().ToTable("Products");
            modelBuilder.Entity<ProductModel>().HasData(
                new ProductModel
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    ProductName = "Dell XPS 13",
                    category = "Laptop",
                    Price = 45000,
                    Quantity = 20
                },
                new ProductModel
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    ProductName = "Hp pavilion 14",
                    category = "Laptop",
                    Price = 72000,
                    Quantity = 15
                },
                new ProductModel
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    ProductName = "Lenovo ideapad slim",
                    category = "Laptop",
                    Price = 58000,
                    Quantity = 14
                });


        }
    }
}
