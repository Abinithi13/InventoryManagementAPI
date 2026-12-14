namespace InventoryManagementAPI.Models;

public sealed class InventoryTransaction
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public InventoryTransactionType Type { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitCost { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime TransactionDateUtc { get; set; } = DateTime.UtcNow;
}

public enum InventoryTransactionType
{
    StockIn = 1,
    StockOut = 2
}
