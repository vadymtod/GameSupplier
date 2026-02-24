using Microsoft.AspNetCore.Identity;

namespace GameSupplier.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(IdentityUser user, IList<string> roles);
}
