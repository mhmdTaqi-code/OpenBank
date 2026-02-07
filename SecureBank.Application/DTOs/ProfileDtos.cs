namespace SecureBank.Application.DTOs;

public record CustomerProfileDto(
    Guid Id,
    string UserId,
    string FullName,
    string Email,
    string Phone,
    string NationalIdNumber,
    int Status,
    DateTime CreatedAt,
    BankAccountSummaryDto? PrimaryAccount
);

public record BankAccountSummaryDto(
    Guid Id,
    string IBAN,
    int AccountType,
    decimal Balance,
    bool IsPrimary
);
