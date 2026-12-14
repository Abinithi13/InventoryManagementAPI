using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Repositories;

public interface ISupplierRepository
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync();
    Task<SupplierResponse?> GetByIdAsync(int id);
    Task<Supplier?> GetTrackedByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludingId = null);
    Task<bool> HasProductsAsync(int id);
    Task AddAsync(Supplier supplier);
    Task SaveChangesAsync();
    Task DeleteAsync(Supplier supplier);
}
