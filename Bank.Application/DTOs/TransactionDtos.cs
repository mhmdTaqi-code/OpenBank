namespace Bank.Application.DTOs;

public record TransactionResponse(
    Guid TransactionId,
    Guid AccountId,
    decimal Amount,
    string Type,
    DateTime CreatedAt,
    string? RelatedAccountNumber,
    string? Note
);

public record PaginatedResponse<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalCount);
