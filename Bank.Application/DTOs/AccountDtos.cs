namespace Bank.Application.DTOs;

public record CreateAccountResponse(Guid Id, string AccountNumber, decimal Balance, DateTime CreatedAt);
public record AccountResponse(Guid Id, string AccountNumber, decimal Balance, DateTime CreatedAt);
