using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Repositories;

public sealed class SupplierRepository(InventoryDbContext dbContext) : ISupplierRepository
{
    public async Task<IReadOnlyList<SupplierResponse>> GetAllAsync() =>
        await dbContext.Suppliers.AsNoTracking()
            .OrderBy(supplier => supplier.Name)
            .Select(supplier => new SupplierResponse(
                supplier.Id, supplier.Name, supplier.ContactName, supplier.Email,
                supplier.Phone, supplier.Address, supplier.Products.Count))
            .ToListAsync();

    public Task<SupplierResponse?> GetByIdAsync(int id) =>
        dbContext.Suppliers.AsNoTracking()
            .Where(supplier => supplier.Id == id)
            .Select(supplier => new SupplierResponse(
                supplier.Id, supplier.Name, supplier.ContactName, supplier.Email,
                supplier.Phone, supplier.Address, supplier.Products.Count))
            .SingleOrDefaultAsync();

    public Task<Supplier?> GetTrackedByIdAsync(int id) =>
        dbContext.Suppliers.SingleOrDefaultAsync(supplier => supplier.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludingId = null) =>
        dbContext.Suppliers.AnyAsync(supplier =>
            supplier.Name == name && (!excludingId.HasValue || supplier.Id != excludingId.Value));

    public Task<bool> HasProductsAsync(int id) =>
        dbContext.Products.AnyAsync(product => product.SupplierId == id);

    public async Task AddAsync(Supplier supplier)
    {
        dbContext.Suppliers.Add(supplier);
        await dbContext.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    public async Task DeleteAsync(Supplier supplier)
    {
        dbContext.Suppliers.Remove(supplier);
        await dbContext.SaveChangesAsync();
    }
}
