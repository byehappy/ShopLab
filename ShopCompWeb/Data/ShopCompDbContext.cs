using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Data;

public class ShopCompDbContext : DbContext
{
    public ShopCompDbContext(DbContextOptions<ShopCompDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<SupplierEntity> Suppliers => Set<SupplierEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<SaleEntity> Sales => Set<SaleEntity>();
    public DbSet<SaleLineEntity> SaleLines => Set<SaleLineEntity>();
    public DbSet<StockMovementEntity> StockMovements => Set<StockMovementEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>(e =>
        {
            e.ToTable("Users");
            e.HasIndex(x => x.Login).IsUnique();
            e.Property(x => x.Login).HasMaxLength(64);
            e.Property(x => x.PasswordHash).HasMaxLength(500);
            e.Property(x => x.FullName).HasMaxLength(256);
            e.Property(x => x.Role).HasMaxLength(32);
        });

        modelBuilder.Entity<CategoryEntity>(e =>
        {
            e.ToTable("Categories");
            e.Property(x => x.Name).HasMaxLength(256);
            e.Property(x => x.Description).HasMaxLength(2000);
        });

        modelBuilder.Entity<SupplierEntity>(e =>
        {
            e.ToTable("Suppliers");
            e.Property(x => x.Name).HasMaxLength(256);
            e.Property(x => x.Phone).HasMaxLength(64);
            e.Property(x => x.Email).HasMaxLength(256);
            e.Property(x => x.Address).HasMaxLength(512);
        });

        modelBuilder.Entity<ProductEntity>(e =>
        {
            e.ToTable("Products");
            e.HasIndex(x => x.Sku).IsUnique();
            e.Property(x => x.Name).HasMaxLength(512);
            e.Property(x => x.Sku).HasMaxLength(128);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Supplier).WithMany(x => x.Products).HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SaleEntity>(e =>
        {
            e.ToTable("Sales");
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.Status).HasConversion<int>();
            e.HasOne(x => x.Seller).WithMany(x => x.Sales).HasForeignKey(x => x.SellerUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SaleLineEntity>(e =>
        {
            e.ToTable("SaleLines");
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.DiscountPercent).HasPrecision(18, 2);
            e.Property(x => x.LineTotal).HasPrecision(18, 2);
            e.HasOne(x => x.Sale).WithMany(x => x.Lines).HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany(x => x.SaleLines).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockMovementEntity>(e =>
        {
            e.ToTable("StockMovements");
            e.Property(x => x.Type).HasConversion<int>();
            e.Property(x => x.Comment).HasMaxLength(512);
            e.HasOne(x => x.Product).WithMany(x => x.StockMovements).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User).WithMany(x => x.StockMovements).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Supplier).WithMany(x => x.StockMovements).HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
