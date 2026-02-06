using System.ComponentModel.DataAnnotations;

namespace Bank.Application.DTOs;

public record DepositRequest(
    [Required] string AccountNumber,
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")] decimal Amount,
    string? Note);

public record WithdrawRequest(
    [Required] string AccountNumber,
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")] decimal Amount,
    string? Note);

public record OperationResponse(Guid TransactionId, DateTime CreatedAt);
