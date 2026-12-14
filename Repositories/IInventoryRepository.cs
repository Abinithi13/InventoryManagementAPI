using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Repositories;

public interface IInventoryRepository
{
    Task<InventoryTransactionResponse> AddAdjustmentAsync(Product product, InventoryTransaction transaction);
    Task<IReadOnlyList<InventoryTransactionResponse>> GetHistoryAsync(int productId, DateTime? fromUtc, DateTime? toUtc, int take);
    Task<StockSummaryResponse> GetSummaryAsync();
}
