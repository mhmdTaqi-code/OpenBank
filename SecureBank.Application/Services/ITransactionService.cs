using SecureBank.Application.DTOs;

namespace SecureBank.Application.Services;

public interface ITransactionService
{
    Task<PagedResultDto<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, string userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResultDto<TransactionDto>> GetAccountTransactionsByIbanAsync(string iban, string userId, int page, int pageSize, CancellationToken cancellationToken = default);
}
