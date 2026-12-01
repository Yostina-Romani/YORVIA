using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YORVIA.Infrastructure.Identity;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.Infrastructure.Persistence
{
    public class YORVIADbContext:IdentityDbContext<ApplicationUser>
    {
        public YORVIADbContext(DbContextOptions<YORVIADbContext> options):base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Brand>().HasIndex(b => b.Slug).IsUnique();
            builder.Entity<Order>(entity =>
            {
                entity.Property(o => o.CustomerName).HasMaxLength(200).IsRequired();
                entity.Property(o => o.CustomerPhone).HasMaxLength(30).IsRequired();
                entity.Property(o => o.Address).HasMaxLength(500).IsRequired();
                entity.Property(o => o.Total).HasPrecision(18, 2);
                entity.HasIndex(o => o.BrandId);

                entity.HasOne(o => o.Brand)
                      .WithMany()
                      .HasForeignKey(o => o.BrandId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
                entity.Property(i => i.ProductName).HasMaxLength(200);

                entity.HasOne(i => i.Order)
                      .WithMany(o => o.Items)
                      .HasForeignKey(i => i.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Product)
                      .WithMany()
                      .HasForeignKey(i => i.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Price).HasPrecision(18, 2);
                entity.HasIndex(p => p.BrandId);

                entity.HasOne(p => p.Brand)
                      .WithMany()
                      .HasForeignKey(p => p.BrandId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
        public DbSet<Product> products { get; set; }
        public DbSet<Brand> brands => Set<Brand>();
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }

    }
}
