using SecureBank.Application.DTOs;

namespace SecureBank.Application.Services;

public interface IAccountService
{
    Task<IReadOnlyList<BankAccountDto>> GetUserAccountsAsync(string userId, CancellationToken cancellationToken = default);
    Task<BankAccountDto?> GetAccountAsync(Guid accountId, string userId, CancellationToken cancellationToken = default);
    Task<BankAccountDto?> CreateSubAccountAsync(string userId, CreateSubAccountRequest request, CancellationToken cancellationToken = default);
}
