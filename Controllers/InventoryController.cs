using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventoryController(IInventoryService inventory) : ControllerBase
{
    [HttpPost("stock-in")]
    [ProducesResponseType<InventoryTransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InventoryTransactionResponse>> StockIn(StockAdjustmentRequest request)
    {
        var transaction = await inventory.StockInAsync(request);
        return CreatedAtAction(
            nameof(GetProductHistory),
            new { productId = transaction.ProductId },
            transaction);
    }

    [HttpPost("stock-out")]
    [ProducesResponseType<InventoryTransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InventoryTransactionResponse>> StockOut(StockAdjustmentRequest request)
    {
        var transaction = await inventory.StockOutAsync(request);
        return CreatedAtAction(
            nameof(GetProductHistory),
            new { productId = transaction.ProductId },
            transaction);
    }

    [HttpGet("products/{productId:int}/transactions")]
    [ProducesResponseType<IReadOnlyList<InventoryTransactionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<InventoryTransactionResponse>>> GetProductHistory(
        int productId,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] int take = 100) =>
        Ok(await inventory.GetHistoryAsync(productId, fromUtc, toUtc, take));

    [HttpGet("summary")]
    [ProducesResponseType<StockSummaryResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<StockSummaryResponse>> GetSummary() =>
        Ok(await inventory.GetSummaryAsync());
}
