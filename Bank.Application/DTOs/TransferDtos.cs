using System.ComponentModel.DataAnnotations;

namespace Bank.Application.DTOs;

public record TransferRequest(
    [Required] Guid FromAccountId,
    [Required] string ToAccountNumber,
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")] decimal Amount,
    string? Note);

public record TransferResponse(Guid TransferId, string Status, DateTime CreatedAt);
