using InventoryManagementAPI.Data;
using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementAPI.Repositories;

public sealed class InventoryRepository(InventoryDbContext dbContext) : IInventoryRepository
{
    public async Task<InventoryTransactionResponse> AddAdjustmentAsync(
        Product product,
        InventoryTransaction transaction)
    {
        transaction.Product = product;
        dbContext.InventoryTransactions.Add(transaction);
        await dbContext.SaveChangesAsync();

        return new InventoryTransactionResponse(
            transaction.Id,
            product.Id,
            product.Sku,
            product.Name,
            transaction.Type.ToString(),
            transaction.Quantity,
            transaction.UnitCost,
            transaction.Reference,
            transaction.Notes,
            transaction.TransactionDateUtc);
    }

    public async Task<IReadOnlyList<InventoryTransactionResponse>> GetHistoryAsync(
        int productId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int take)
    {
        var query = dbContext.InventoryTransactions.AsNoTracking()
            .Where(transaction => transaction.ProductId == productId);

        if (fromUtc.HasValue)
            query = query.Where(transaction => transaction.TransactionDateUtc >= fromUtc.Value);

        if (toUtc.HasValue)
            query = query.Where(transaction => transaction.TransactionDateUtc <= toUtc.Value);

        return await query
            .OrderByDescending(transaction => transaction.TransactionDateUtc)
            .ThenByDescending(transaction => transaction.Id)
            .Take(take)
            .Select(transaction => new InventoryTransactionResponse(
                transaction.Id,
                transaction.ProductId,
                transaction.Product.Sku,
                transaction.Product.Name,
                transaction.Type.ToString(),
                transaction.Quantity,
                transaction.UnitCost,
                transaction.Reference,
                transaction.Notes,
                transaction.TransactionDateUtc))
            .ToListAsync();
    }

    public async Task<StockSummaryResponse> GetSummaryAsync()
    {
        var summary = await dbContext.Products.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(products => new
            {
                ProductCount = products.Count(),
                TotalUnitsOnHand = products.Sum(product => (long?)product.QuantityOnHand) ?? 0,
                TotalInventoryValue = products.Sum(product => (decimal?)(product.UnitPrice * product.QuantityOnHand)) ?? 0,
                LowStockProductCount = products.Count(product => product.QuantityOnHand <= product.ReorderLevel)
            })
            .SingleOrDefaultAsync();

        return summary is null
            ? new StockSummaryResponse(0, 0, 0, 0)
            : new StockSummaryResponse(
                summary.ProductCount,
                summary.TotalUnitsOnHand,
                summary.TotalInventoryValue,
                summary.LowStockProductCount);
    }
}
