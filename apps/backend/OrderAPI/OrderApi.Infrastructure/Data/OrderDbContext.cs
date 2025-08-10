using Microsoft.EntityFrameworkCore;
using OrderApi.Domain.Entities;

namespace OrderApi.Infrastructure.Data
{
    public class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
    {
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd(); // Ensure Id is auto-incremented
                entity.Property(e => e.ExternalOrderId).IsRequired();
                entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Tax).HasColumnType("decimal(10,2)");
                entity.Property(e => e.ShippingCost).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PaymentStatus).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ShippingAddress).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Items).HasColumnType("nvarchar(max)");
                entity.Property(e => e.OrderedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.ClientId);
                entity.HasIndex(e => e.OrderedDate);
                entity.HasIndex(e => e.ExternalOrderId);
            });
        }
    }
}