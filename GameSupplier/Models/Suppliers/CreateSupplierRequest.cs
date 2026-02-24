using System.ComponentModel.DataAnnotations;

namespace GameSupplier.Models.Suppliers;

public sealed class CreateSupplierRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = null!;

    [Url]
    [StringLength(500)]
    public string? WebsiteUrl { get; init; }

    public bool IsActive { get; init; } = true;
}

