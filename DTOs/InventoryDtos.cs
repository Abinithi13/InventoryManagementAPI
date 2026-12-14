using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs;

public sealed class StockAdjustmentRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? UnitCost { get; init; }

    [StringLength(100)]
    public string? Reference { get; init; }

    [StringLength(500)]
    public string? Notes { get; init; }
}

public sealed record InventoryTransactionResponse(
    long Id,
    int ProductId,
    string ProductSku,
    string ProductName,
    string Type,
    int Quantity,
    decimal? UnitCost,
    string? Reference,
    string? Notes,
    DateTime TransactionDateUtc);

public sealed record StockSummaryResponse(
    int ProductCount,
    long TotalUnitsOnHand,
    decimal TotalInventoryValue,
    int LowStockProductCount);
