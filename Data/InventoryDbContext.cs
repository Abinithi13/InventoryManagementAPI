using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Data;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasData(
                new Category { Id = 1, Name = "Office Supplies", Description = "Paper, writing tools, and desk essentials." },
                new Category { Id = 2, Name = "Electronics", Description = "Computer and electronic equipment." });
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.ContactName).HasMaxLength(100);
            entity.Property(x => x.Email).HasMaxLength(254);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Address).HasMaxLength(300);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasIndex(x => x.Email);
            entity.HasMany(x => x.Products)
                .WithOne(x => x.Supplier)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasData(
                new Supplier { Id = 1, Name = "Northwind Office Supply", ContactName = "Jordan Lee", Email = "orders@northwind.example", Phone = "555-0101", Address = "100 Market Street" },
                new Supplier { Id = 2, Name = "Contoso Electronics", ContactName = "Taylor Morgan", Email = "sales@contoso.example", Phone = "555-0102", Address = "200 Technology Way" });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Sku).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
            entity.Property(x => x.RowVersion).IsRowVersion();
            entity.HasIndex(x => x.Sku).IsUnique();
            entity.HasIndex(x => new { x.CategoryId, x.SupplierId });
            entity.HasIndex(x => x.Name);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Products_UnitPrice_NonNegative", "[UnitPrice] >= 0");
                table.HasCheckConstraint("CK_Products_QuantityOnHand_NonNegative", "[QuantityOnHand] >= 0");
                table.HasCheckConstraint("CK_Products_ReorderLevel_NonNegative", "[ReorderLevel] >= 0");
            });
            entity.HasData(
                new Product { Id = 1, Sku = "PAPER-A4-001", Name = "A4 Printer Paper", Description = "500-sheet ream of standard A4 paper.", UnitPrice = 6.99m, QuantityOnHand = 120, ReorderLevel = 20, CategoryId = 1, SupplierId = 1, CreatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 2, Sku = "MOUSE-WL-001", Name = "Wireless Mouse", Description = "Ergonomic wireless mouse with USB receiver.", UnitPrice = 24.50m, QuantityOnHand = 8, ReorderLevel = 10, CategoryId = 2, SupplierId = 2, CreatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) });
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.Quantity).IsRequired();
            entity.Property(x => x.UnitCost).HasPrecision(18, 2);
            entity.Property(x => x.Reference).HasMaxLength(100);
            entity.Property(x => x.Notes).HasMaxLength(500);
            entity.Property(x => x.TransactionDateUtc).IsRequired();
            entity.HasIndex(x => new { x.ProductId, x.TransactionDateUtc });
            entity.ToTable(table => table.HasCheckConstraint("CK_InventoryTransactions_Quantity_Positive", "[Quantity] > 0"));
            entity.HasOne(x => x.Product)
                .WithMany(x => x.InventoryTransactions)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
