using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using InventoryManagementAPI.Repositories;

namespace InventoryManagementAPI.Services;

public sealed class CategoryService(ICategoryRepository categories) : ICategoryService
{
    public Task<IReadOnlyList<CategoryResponse>> GetAllAsync() => categories.GetAllAsync();

    public async Task<CategoryResponse> GetByIdAsync(int id) =>
        await categories.GetByIdAsync(id) ?? throw ApiExceptionFactory.NotFound($"Category {id} was not found.");

    public async Task<CategoryResponse> CreateAsync(CategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await categories.NameExistsAsync(name))
            throw ApiExceptionFactory.Conflict($"A category named '{name}' already exists.");

        var category = new Category { Name = name, Description = NormalizeOptional(request.Description) };
        await categories.AddAsync(category);
        return await GetByIdAsync(category.Id);
    }

    public async Task<CategoryResponse> UpdateAsync(int id, CategoryRequest request)
    {
        var category = await categories.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Category {id} was not found.");
        var name = request.Name.Trim();
        if (await categories.NameExistsAsync(name, id))
            throw ApiExceptionFactory.Conflict($"A category named '{name}' already exists.");

        category.Name = name;
        category.Description = NormalizeOptional(request.Description);
        await categories.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await categories.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Category {id} was not found.");
        if (await categories.HasProductsAsync(id))
            throw ApiExceptionFactory.Conflict("Categories assigned to products cannot be deleted.");

        await categories.DeleteAsync(category);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
