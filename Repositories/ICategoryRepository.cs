using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<CategoryResponse>> GetAllAsync();
    Task<CategoryResponse?> GetByIdAsync(int id);
    Task<Category?> GetTrackedByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludingId = null);
    Task<bool> HasProductsAsync(int id);
    Task AddAsync(Category category);
    Task SaveChangesAsync();
    Task DeleteAsync(Category category);
}
