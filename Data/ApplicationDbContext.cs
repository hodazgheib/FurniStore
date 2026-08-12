using FurniStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FurniStore.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }

        public DbSet<Coupon> Coupons { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    Id = 1,
                    Code = "SAVE10",
                    DiscountPercentage = 10
                },
                new Coupon
                {
                    Id = 2,
                    Code = "SAVE20",
                    DiscountPercentage = 20
                },
                new Coupon
                {
                    Id = 3,
                    Code = "WELCOME15",
                    DiscountPercentage = 15
                }
            );
        }
    }   
}