using InventoryManagementAPI.DTOs;

namespace InventoryManagementAPI.Services;

public interface IInventoryService
{
    Task<InventoryTransactionResponse> StockInAsync(StockAdjustmentRequest request);
    Task<InventoryTransactionResponse> StockOutAsync(StockAdjustmentRequest request);
    Task<IReadOnlyList<InventoryTransactionResponse>> GetHistoryAsync(int productId, DateTime? fromUtc, DateTime? toUtc, int take);
    Task<StockSummaryResponse> GetSummaryAsync();
}
