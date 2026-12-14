using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync();
    Task<SupplierResponse> GetByIdAsync(int id);
    Task<SupplierResponse> CreateAsync(SupplierRequest request);
    Task<SupplierResponse> UpdateAsync(int id, SupplierRequest request);
    Task DeleteAsync(int id);
}
