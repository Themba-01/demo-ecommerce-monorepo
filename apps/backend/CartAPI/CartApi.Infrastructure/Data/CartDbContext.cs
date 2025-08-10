using Microsoft.EntityFrameworkCore;
using CartApi.Domain.Entities;

namespace CartApi.Infrastructure.Data
{
    public class CartDbContext : DbContext
    {
        public CartDbContext(DbContextOptions<CartDbContext> options) : base(options) { }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.Property(e => e.UserId).IsRequired(false);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.Property(e => e.SessionId).HasMaxLength(36).IsRequired(false);
                entity.HasIndex(e => e.UserId).HasDatabaseName("idx_cart_userid");
                entity.HasIndex(e => e.SessionId).HasDatabaseName("idx_cart_sessionid");
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)"); // Non-nullable
                entity.Property(e => e.ProductId).IsRequired();
                entity.Property(e => e.ProductVariantId).IsRequired(false);
                entity.HasOne(e => e.Cart)
                      .WithMany(c => c.Items)
                      .HasForeignKey(e => e.CartId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_CartItems_Carts_CartId");
                entity.Ignore(e => e.Product); // Ignore Product navigation property
                entity.Ignore(e => e.ProductVariant); // Ignore ProductVariant navigation property
                entity.ToTable(t => t.HasCheckConstraint("CHK_CartItem_Quantity", "Quantity >= 1"));
                entity.HasIndex(e => e.CartId).HasDatabaseName("idx_cartitem_cartid");
            });
        }
    }
}