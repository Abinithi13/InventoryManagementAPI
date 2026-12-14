using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Repositories;

public sealed class CategoryRepository(InventoryDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync() =>
        await dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse(
                category.Id, category.Name, category.Description, category.Products.Count))
            .ToListAsync();

    public Task<CategoryResponse?> GetByIdAsync(int id) =>
        dbContext.Categories.AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryResponse(
                category.Id, category.Name, category.Description, category.Products.Count))
            .SingleOrDefaultAsync();

    public Task<Category?> GetTrackedByIdAsync(int id) =>
        dbContext.Categories.SingleOrDefaultAsync(category => category.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludingId = null) =>
        dbContext.Categories.AnyAsync(category =>
            category.Name == name && (!excludingId.HasValue || category.Id != excludingId.Value));

    public Task<bool> HasProductsAsync(int id) =>
        dbContext.Products.AnyAsync(product => product.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    public async Task DeleteAsync(Category category)
    {
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();
    }
}
