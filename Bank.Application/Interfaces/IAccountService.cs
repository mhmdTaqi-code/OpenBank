using Bank.Application.DTOs;

namespace Bank.Application.Interfaces;

public interface IAccountService
{
    Task<CreateAccountResponse> CreateAccountAsync(string userId);
    Task<IEnumerable<AccountResponse>> GetAccountsAsync(string userId);
    Task<AccountResponse> GetAccountByIdAsync(Guid accountId, string userId);
    Task<OperationResponse> DepositAsync(DepositRequest request, string userId, bool isAdmin);
    Task<OperationResponse> WithdrawAsync(WithdrawRequest request, string userId);
}
