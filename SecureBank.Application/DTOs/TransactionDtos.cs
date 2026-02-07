namespace SecureBank.Application.DTOs;

public record TransactionDto(
    Guid Id,
    int Type,
    decimal Amount,
    Guid? FromAccountId,
    Guid? ToAccountId,
    string? CounterpartyIban,
    string? Note,
    Guid? ReferenceId,
    DateTime CreatedAt
);

public record PagedResultDto<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
