using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using InventoryManagementAPI.Repositories;

namespace InventoryManagementAPI.Services;

public sealed class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    ISupplierRepository suppliers) : IProductService
{
    public Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, int? categoryId, int? supplierId) =>
        products.GetAllAsync(search, categoryId, supplierId);

    public Task<IReadOnlyList<ProductResponse>> GetLowStockAsync() => products.GetLowStockAsync();

    public async Task<ProductResponse> GetByIdAsync(int id) =>
        await products.GetByIdAsync(id) ?? throw ApiExceptionFactory.NotFound($"Product {id} was not found.");

    public async Task<ProductResponse> CreateAsync(ProductRequest request)
    {
        var sku = request.Sku.Trim();
        await ValidateReferencesAsync(request.CategoryId, request.SupplierId);
        if (await products.SkuExistsAsync(sku))
            throw ApiExceptionFactory.Conflict($"A product with SKU '{sku}' already exists.");

        var now = DateTime.UtcNow;
        var product = new Product
        {
            Sku = sku,
            Name = request.Name.Trim(),
            Description = NormalizeOptional(request.Description),
            UnitPrice = request.UnitPrice,
            ReorderLevel = request.ReorderLevel,
            CategoryId = request.CategoryId,
            SupplierId = request.SupplierId,
            QuantityOnHand = 0,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await products.AddAsync(product);
        return await GetByIdAsync(product.Id);
    }

    public async Task<ProductResponse> UpdateAsync(int id, ProductRequest request)
    {
        var product = await products.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Product {id} was not found.");
        var sku = request.Sku.Trim();
        await ValidateReferencesAsync(request.CategoryId, request.SupplierId);
        if (await products.SkuExistsAsync(sku, id))
            throw ApiExceptionFactory.Conflict($"A product with SKU '{sku}' already exists.");

        product.Sku = sku;
        product.Name = request.Name.Trim();
        product.Description = NormalizeOptional(request.Description);
        product.UnitPrice = request.UnitPrice;
        product.ReorderLevel = request.ReorderLevel;
        product.CategoryId = request.CategoryId;
        product.SupplierId = request.SupplierId;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await products.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await products.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Product {id} was not found.");
        if (await products.HasTransactionsAsync(id))
            throw ApiExceptionFactory.Conflict("Products with inventory history cannot be deleted.");

        await products.DeleteAsync(product);
    }

    private async Task ValidateReferencesAsync(int categoryId, int supplierId)
    {
        if (await categories.GetByIdAsync(categoryId) is null)
            throw ApiExceptionFactory.BadRequest($"Category {categoryId} was not found.");
        if (await suppliers.GetByIdAsync(supplierId) is null)
            throw ApiExceptionFactory.BadRequest($"Supplier {supplierId} was not found.");
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
