using System.ComponentModel.DataAnnotations;

namespace GameSupplier.Models.Auth;

public sealed record LoginRequest(
    [Required] [EmailAddress] string Email,
    [Required] [MinLength(6)] string Password);
