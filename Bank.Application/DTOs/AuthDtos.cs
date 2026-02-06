using System.ComponentModel.DataAnnotations;

namespace Bank.Application.DTOs;

public record RegisterRequest(
    [Required] string Email,
    [Required][MinLength(8)] string Password,
    [Required] string FullName);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);

public record AuthResponse(string Token, string Email, string FullName);
