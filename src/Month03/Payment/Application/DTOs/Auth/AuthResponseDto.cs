namespace Month03.Payment.Application.DTOs.Auth;

public sealed class AuthResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = default!;
    public string Token { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
}
