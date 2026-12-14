using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Repositories;

public sealed class ProductRepository(InventoryDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, int? categoryId, int? supplierId)
    {
        var query = dbContext.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(product =>
                product.Name.Contains(term) ||
                product.Sku.Contains(term) ||
                (product.Description != null && product.Description.Contains(term)));
        }

        if (categoryId.HasValue)
            query = query.Where(product => product.CategoryId == categoryId.Value);

        if (supplierId.HasValue)
            query = query.Where(product => product.SupplierId == supplierId.Value);

        return await query
            .OrderBy(product => product.Name)
            .Select(product => new ProductResponse(
                product.Id, product.Sku, product.Name, product.Description, product.UnitPrice,
                product.QuantityOnHand, product.ReorderLevel, product.CategoryId, product.Category.Name,
                product.SupplierId, product.Supplier.Name, product.CreatedAtUtc, product.UpdatedAtUtc))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ProductResponse>> GetLowStockAsync() =>
        await dbContext.Products.AsNoTracking()
            .Where(product => product.QuantityOnHand <= product.ReorderLevel)
            .OrderBy(product => product.QuantityOnHand)
            .Select(product => new ProductResponse(
                product.Id, product.Sku, product.Name, product.Description, product.UnitPrice,
                product.QuantityOnHand, product.ReorderLevel, product.CategoryId, product.Category.Name,
                product.SupplierId, product.Supplier.Name, product.CreatedAtUtc, product.UpdatedAtUtc))
            .ToListAsync();

    public Task<ProductResponse?> GetByIdAsync(int id) =>
        dbContext.Products.AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new ProductResponse(
                product.Id, product.Sku, product.Name, product.Description, product.UnitPrice,
                product.QuantityOnHand, product.ReorderLevel, product.CategoryId, product.Category.Name,
                product.SupplierId, product.Supplier.Name, product.CreatedAtUtc, product.UpdatedAtUtc))
            .SingleOrDefaultAsync();

    public Task<Product?> GetTrackedByIdAsync(int id) =>
        dbContext.Products.SingleOrDefaultAsync(product => product.Id == id);

    public Task<bool> SkuExistsAsync(string sku, int? excludingId = null) =>
        dbContext.Products.AnyAsync(product =>
            product.Sku == sku && (!excludingId.HasValue || product.Id != excludingId.Value));

    public Task<bool> HasTransactionsAsync(int id) =>
        dbContext.InventoryTransactions.AnyAsync(transaction => transaction.ProductId == id);

    public async Task AddAsync(Product product)
    {
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    public async Task DeleteAsync(Product product)
    {
        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync();
    }
}
