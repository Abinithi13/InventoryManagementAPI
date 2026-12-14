using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;
using InventoryManagementAPI.Repositories;

namespace InventoryManagementAPI.Services;

public sealed class InventoryService(
    IProductRepository products,
    IInventoryRepository inventory) : IInventoryService
{
    public Task<InventoryTransactionResponse> StockInAsync(StockAdjustmentRequest request) =>
        AdjustStockAsync(request, InventoryTransactionType.StockIn);

    public Task<InventoryTransactionResponse> StockOutAsync(StockAdjustmentRequest request) =>
        AdjustStockAsync(request, InventoryTransactionType.StockOut);

    public async Task<IReadOnlyList<InventoryTransactionResponse>> GetHistoryAsync(
        int productId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int take)
    {
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc > toUtc)
            throw ApiExceptionFactory.BadRequest("'fromUtc' must be earlier than or equal to 'toUtc'.");
        if (take is < 1 or > 500)
            throw ApiExceptionFactory.BadRequest("'take' must be between 1 and 500.");
        if (await products.GetByIdAsync(productId) is null)
            throw ApiExceptionFactory.NotFound($"Product {productId} was not found.");

        return await inventory.GetHistoryAsync(productId, fromUtc, toUtc, take);
    }

    public Task<StockSummaryResponse> GetSummaryAsync() => inventory.GetSummaryAsync();

    private async Task<InventoryTransactionResponse> AdjustStockAsync(
        StockAdjustmentRequest request,
        InventoryTransactionType type)
    {
        var product = await products.GetTrackedByIdAsync(request.ProductId)
            ?? throw ApiExceptionFactory.NotFound($"Product {request.ProductId} was not found.");

        if (type == InventoryTransactionType.StockOut && product.QuantityOnHand < request.Quantity)
            throw ApiExceptionFactory.BadRequest(
                $"Cannot remove {request.Quantity} units; only {product.QuantityOnHand} are currently in stock.");

        if (type == InventoryTransactionType.StockIn &&
            request.Quantity > int.MaxValue - product.QuantityOnHand)
            throw ApiExceptionFactory.BadRequest("The requested stock-in quantity exceeds the supported stock limit.");

        product.QuantityOnHand = type == InventoryTransactionType.StockIn
            ? product.QuantityOnHand + request.Quantity
            : product.QuantityOnHand - request.Quantity;
        product.UpdatedAtUtc = DateTime.UtcNow;

        var transaction = new InventoryTransaction
        {
            ProductId = product.Id,
            Type = type,
            Quantity = request.Quantity,
            UnitCost = request.UnitCost,
            Reference = NormalizeOptional(request.Reference),
            Notes = NormalizeOptional(request.Notes),
            TransactionDateUtc = DateTime.UtcNow
        };

        return await inventory.AddAdjustmentAsync(product, transaction);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
