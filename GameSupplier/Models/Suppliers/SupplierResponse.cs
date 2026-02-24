namespace GameSupplier.Models.Suppliers;

public sealed record SupplierResponse(
    Guid Id,
    string Name,
    string? WebsiteUrl,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

