using Bulky.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<OrderHeader> OrderHeader { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
                new Category { Id = 2, Name = "SciFi", DisplayOrder = 2 },
                new Category { Id = 3, Name = "History", DisplayOrder = 3 }
            );
            modelBuilder.Entity<Company>().HasData(
        new Company
        {
            Id = 1,
            Name = "Tech Solutions Pvt Ltd",
            PhoneNumber = "9876543210",
            StreetAddress = "123 MG Road",
            City = "Bengaluru",
            State = "Karnataka",
            PostalCode = "560001"
        },
        new Company
        {
            Id = 2,
            Name = "GreenMart Enterprises",
            PhoneNumber = "9123456789",
            StreetAddress = "45 Park Street",
            City = "Kolkata",
            State = "West Bengal",
            PostalCode = "700016"
        }
    );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Title = "Fortune of Time",
                    Author = "Billy Spark",
                    Description = "Epic time adventure with mystery twists.",
                    ISBN = "SWD9999001",
                    ListPrice = 99,
                    Price = 90,
                    Price50 = 85,
                    Price100 = 80,
                    CategoryId = 1,
                    ImageUrl = "",
                    QuantityAvailable = 100,   // ✅ new
                    QuantitySold = 30
                },
                new Product
                {
                    Id = 2,
                    Title = "Dark Skies",
                    Author = "Nancy Hoover",
                    Description = "SciFi thriller set in a dystopian future.",
                    ISBN = "CAW777777701",
                    ListPrice = 40,
                    Price = 30,
                    Price50 = 25,
                    Price100 = 20,
                    CategoryId = 2,
                    ImageUrl = "",
                    QuantityAvailable = 90,   // ✅ new
                    QuantitySold = 40
                },
                new Product
                {
                    Id = 3,
                    Title = "Vanish in the Sunset",
                    Author = "Julian Button",
                    Description = "Romantic drama about disappearing love.",
                    ISBN = "RITO5555501",
                    ListPrice = 55,
                    Price = 50,
                    Price50 = 40,
                    Price100 = 35,
                    CategoryId = 3,
                    ImageUrl = "",
                    QuantityAvailable = 201,   // ✅ new
                    QuantitySold = 3
                },
                new Product
                {
                    Id = 4,
                    Title = "Cotton Candy",
                    Author = "Abby Muscles",
                    Description = "Sweet children’s fantasy novel.",
                    ISBN = "WS3333333301",
                    ListPrice = 70,
                    Price = 65,
                    Price50 = 60,
                    Price100 = 55,
                    CategoryId = 1,
                    ImageUrl = "",
                    QuantityAvailable = 767,   // ✅ new
                    QuantitySold = 346
                },
                new Product
                {
                    Id = 5,
                    Title = "Rock in the Ocean",
                    Author = "Ron Parker",
                    Description = "Adventure novel about survival in nature.",
                    ISBN = "SOTJ1111111101",
                    ListPrice = 30,
                    Price = 27,
                    Price50 = 25,
                    Price100 = 20,
                    CategoryId = 2,
                    ImageUrl = "",
                    QuantityAvailable = 50,   // ✅ new
                    QuantitySold = 48
                },
                new Product
                {
                    Id = 6,
                    Title = "Leaves and Wonders",
                    Author = "Laura Phantom",
                    Description = "Historical fiction with deep meaning.",
                    ISBN = "FOT000000001",
                    ListPrice = 25,
                    Price = 23,
                    Price50 = 22,
                    Price100 = 20,
                    CategoryId = 3,
                    ImageUrl = "",
                    QuantityAvailable = 150,   // ✅ new
                    QuantitySold = 100
                },
                new Product
                {
                    Id = 7,
                    Title = "Edge of Tomorrow",
                    Author = "Tom Ridge",
                    Description = "Action-packed military SciFi thriller.",
                    ISBN = "SCI2025001",
                    ListPrice = 120,
                    Price = 100,
                    Price50 = 95,
                    Price100 = 90,
                    CategoryId = 2,
                    ImageUrl = "",
                    QuantityAvailable = 245,   // ✅ new
                    QuantitySold = 132
                },
                new Product
                {
                    Id = 8,
                    Title = "Shadows of the Past",
                    Author = "Emily Stone",
                    Description = "A suspenseful historical drama.",
                    ISBN = "HIS30303001",
                    ListPrice = 80,
                    Price = 70,
                    Price50 = 65,
                    Price100 = 60,
                    CategoryId = 3,
                    ImageUrl = "",
                    QuantityAvailable = 672,   // ✅ new
                    QuantitySold = 503
                },
                new Product
                {
                    Id = 9,
                    Title = "Battle for Tomorrow",
                    Author = "Chris Nolan",
                    Description = "Epic battle between humans and AI.",
                    ISBN = "ACT10101001",
                    ListPrice = 150,
                    Price = 140,
                    Price50 = 130,
                    Price100 = 120,
                    CategoryId = 1,
                    ImageUrl = "",
                    QuantityAvailable = 346,   // ✅ new
                    QuantitySold = 289
                },
                new Product
                {
                    Id = 10,
                    Title = "Stars Beyond Reach",
                    Author = "Sophia Bright",
                    Description = "Journey across galaxies in search of life.",
                    ISBN = "SCI50505001",
                    ListPrice = 200,
                    Price = 180,
                    Price50 = 170,
                    Price100 = 160,
                    CategoryId = 2,
                    ImageUrl = "",
                    QuantityAvailable = 654,   // ✅ new
                    QuantitySold = 108
                }
            );


        }

    }
}
