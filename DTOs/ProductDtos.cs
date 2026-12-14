using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs;

public sealed class ProductRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Sku { get; init; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; init; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal UnitPrice { get; init; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; init; }
}

public sealed record ProductResponse(
    int Id,
    string Sku,
    string Name,
    string? Description,
    decimal UnitPrice,
    int QuantityOnHand,
    int ReorderLevel,
    int CategoryId,
    string CategoryName,
    int SupplierId,
    string SupplierName,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
