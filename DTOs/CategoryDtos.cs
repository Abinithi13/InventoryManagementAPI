using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.DTOs;

public sealed class CategoryRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }
}

public sealed record CategoryResponse(int Id, string Name, string? Description, int ProductCount);
