using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs;

public sealed class SupplierRequest
{
    [Required, StringLength(150, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [StringLength(100)]
    public string? ContactName { get; init; }

    [EmailAddress, StringLength(254)]
    public string? Email { get; init; }

    [Phone, StringLength(30)]
    public string? Phone { get; init; }

    [StringLength(300)]
    public string? Address { get; init; }
}

public sealed record SupplierResponse(
    int Id,
    string Name,
    string? ContactName,
    string? Email,
    string? Phone,
    string? Address,
    int ProductCount);
