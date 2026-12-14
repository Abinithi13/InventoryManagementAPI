using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, int? categoryId, int? supplierId);
    Task<IReadOnlyList<ProductResponse>> GetLowStockAsync();
    Task<ProductResponse> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(ProductRequest request);
    Task<ProductResponse> UpdateAsync(int id, ProductRequest request);
    Task DeleteAsync(int id);
}
