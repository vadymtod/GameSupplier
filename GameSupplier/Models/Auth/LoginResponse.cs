namespace GameSupplier.Models.Auth;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAt);
