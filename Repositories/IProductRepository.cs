using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, int? categoryId, int? supplierId);
    Task<IReadOnlyList<ProductResponse>> GetLowStockAsync();
    Task<ProductResponse?> GetByIdAsync(int id);
    Task<Product?> GetTrackedByIdAsync(int id);
    Task<bool> SkuExistsAsync(string sku, int? excludingId = null);
    Task<bool> HasTransactionsAsync(int id);
    Task AddAsync(Product product);
    Task SaveChangesAsync();
    Task DeleteAsync(Product product);
}
