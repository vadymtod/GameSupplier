namespace GameSupplier.Domain.Entities;

public sealed class GameSupplier
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? WebsiteUrl { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    private GameSupplier()
    {
        // Required by EF Core
    }

    public GameSupplier(string name, string? websiteUrl, bool isActive = true)
    {
        UpdateCore(name, websiteUrl, isActive);
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(string name, string? websiteUrl, bool isActive)
    {
        UpdateCore(name, websiteUrl, isActive);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void UpdateCore(string name, string? websiteUrl, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        Name = name.Trim();
        WebsiteUrl = string.IsNullOrWhiteSpace(websiteUrl) ? null : websiteUrl.Trim();
        IsActive = isActive;
    }
}

