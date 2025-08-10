using Microsoft.EntityFrameworkCore;
using ProductApi.Domain.Entities;

namespace ProductApi.Infrastructure.Data
{
    public class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<Category> Categories { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.Image).HasMaxLength(255);
                entity.Property(e => e.IsFeatured).IsRequired();
                entity.Property(e => e.CategoryId).IsRequired(); // Foreign key
                entity.Property(e => e.Version).IsRequired();
                entity.HasOne(e => e.Category) 
                      .WithMany()
                      .HasForeignKey(e => e.CategoryId)
                      .HasConstraintName("FK_Products_Categories")
                      .OnDelete(DeleteBehavior.Restrict);
                entity.ToTable(t => t.HasCheckConstraint("CHK_Quantity", "Quantity >= 0"));
                entity.HasIndex(e => e.IsFeatured).HasDatabaseName("idx_is_featured");
                entity.HasIndex(e => e.CategoryId).HasDatabaseName("idx_category_id");
                entity.HasIndex(e => e.Price).HasDatabaseName("idx_products_price");
                entity.HasIndex(e => e.Name).HasDatabaseName("idx_products_name");
                entity.HasIndex(e => e.Version).HasDatabaseName("idx_version"); 
            });

            modelBuilder.Entity<ProductVariant>(entity =>
            {
                entity.Property(e => e.Size).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Color).HasMaxLength(50);
                entity.Property(e => e.StockQuantity).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
                entity.HasOne(e => e.Product)
                      .WithMany(p => p.Variants)
                      .HasForeignKey(e => e.ProductId)
                      .HasConstraintName("FK_ProductVariants_Products")
                      .OnDelete(DeleteBehavior.Cascade);
                entity.ToTable(t => t.HasCheckConstraint("CHK_StockQuantity", "StockQuantity >= 0"));
                entity.HasIndex(e => e.ProductId).HasDatabaseName("idx_productvariants_productid");
            });

            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.Property(e => e.ImageUrl).IsRequired().HasMaxLength(255);
                entity.Property(e => e.IsPrimary).IsRequired();
                entity.HasOne(e => e.Product)
                      .WithMany(p => p.Images)
                      .HasForeignKey(e => e.ProductId)
                      .HasConstraintName("FK_ProductImages_Products")
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.ProductId).HasDatabaseName("idx_productimages_productid");
            });

            modelBuilder.Entity<ProductAttribute>(entity =>
            {
                entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Value).IsRequired().HasMaxLength(255);
                entity.HasOne(e => e.Product)
                      .WithMany(p => p.Attributes)
                      .HasForeignKey(e => e.ProductId)
                      .HasConstraintName("FK_ProductAttributes_Products")
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.ProductId).HasDatabaseName("idx_productattributes_productid");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Description).HasMaxLength(500);
            });
        }
    }
}