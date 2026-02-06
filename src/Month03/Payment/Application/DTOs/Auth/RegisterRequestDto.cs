namespace Month03.Payment.Application.DTOs.Auth;

public sealed class RegisterRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}
