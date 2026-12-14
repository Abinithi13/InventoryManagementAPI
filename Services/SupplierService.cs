using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using InventoryManagementAPI.Repositories;

namespace InventoryManagementAPI.Services;

public sealed class SupplierService(ISupplierRepository suppliers) : ISupplierService
{
    public Task<IReadOnlyList<SupplierResponse>> GetAllAsync() => suppliers.GetAllAsync();

    public async Task<SupplierResponse> GetByIdAsync(int id) =>
        await suppliers.GetByIdAsync(id) ?? throw ApiExceptionFactory.NotFound($"Supplier {id} was not found.");

    public async Task<SupplierResponse> CreateAsync(SupplierRequest request)
    {
        var name = request.Name.Trim();
        if (await suppliers.NameExistsAsync(name))
            throw ApiExceptionFactory.Conflict($"A supplier named '{name}' already exists.");

        var supplier = new Supplier
        {
            Name = name,
            ContactName = NormalizeOptional(request.ContactName),
            Email = NormalizeOptional(request.Email),
            Phone = NormalizeOptional(request.Phone),
            Address = NormalizeOptional(request.Address)
        };
        await suppliers.AddAsync(supplier);
        return await GetByIdAsync(supplier.Id);
    }

    public async Task<SupplierResponse> UpdateAsync(int id, SupplierRequest request)
    {
        var supplier = await suppliers.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Supplier {id} was not found.");
        var name = request.Name.Trim();
        if (await suppliers.NameExistsAsync(name, id))
            throw ApiExceptionFactory.Conflict($"A supplier named '{name}' already exists.");

        supplier.Name = name;
        supplier.ContactName = NormalizeOptional(request.ContactName);
        supplier.Email = NormalizeOptional(request.Email);
        supplier.Phone = NormalizeOptional(request.Phone);
        supplier.Address = NormalizeOptional(request.Address);
        await suppliers.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var supplier = await suppliers.GetTrackedByIdAsync(id)
            ?? throw ApiExceptionFactory.NotFound($"Supplier {id} was not found.");
        if (await suppliers.HasProductsAsync(id))
            throw ApiExceptionFactory.Conflict("Suppliers assigned to products cannot be deleted.");

        await suppliers.DeleteAsync(supplier);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
