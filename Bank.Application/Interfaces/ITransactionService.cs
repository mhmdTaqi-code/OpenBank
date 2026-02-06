using Bank.Application.DTOs;

namespace Bank.Application.Interfaces;

public interface ITransactionService
{
    Task<PaginatedResponse<TransactionResponse>> GetTransactionsAsync(Guid accountId, string userId, int page, int pageSize);
}
