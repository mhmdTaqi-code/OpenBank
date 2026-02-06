using Bank.Application.DTOs;
using Bank.Application.Exceptions;
using Bank.Application.Interfaces;
using Bank.Domain.Entities;
using Bank.Domain.Enums;
using Bank.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly BankDbContext _context;

    public AccountService(BankDbContext context)
    {
        _context = context;
    }

    public async Task<CreateAccountResponse> CreateAccountAsync(string userId)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            AccountNumber = GenerateAccountNumber(),
            Balance = 0m,
            CreatedAt = DateTime.UtcNow
        };

        _context.Accounts.Add(account);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("unique") == true ||
                                             ex.InnerException?.Message.Contains("duplicate") == true)
        {
            account.AccountNumber = GenerateAccountNumber();
            await _context.SaveChangesAsync();
        }

        return new CreateAccountResponse(account.Id, account.AccountNumber, account.Balance, account.CreatedAt);
    }

    public async Task<IEnumerable<AccountResponse>> GetAccountsAsync(string userId)
    {
        return await _context.Accounts
            .Where(a => a.OwnerId == userId)
            .Select(a => new AccountResponse(a.Id, a.AccountNumber, a.Balance, a.CreatedAt))
            .ToListAsync();
    }

    public async Task<AccountResponse> GetAccountByIdAsync(Guid accountId, string userId)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId);

        if (account == null)
            throw new NotFoundException("Account not found or you do not have access.");

        return new AccountResponse(account.Id, account.AccountNumber, account.Balance, account.CreatedAt);
    }

    public async Task<OperationResponse> DepositAsync(DepositRequest request, string userId, bool isAdmin)
    {
        if (request.Amount <= 0)
            throw new AppException("Amount must be positive.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM \"Accounts\" WHERE \"AccountNumber\" = {0} FOR UPDATE", request.AccountNumber);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.AccountNumber);

            if (account == null)
                throw new NotFoundException("Account not found.");

            if (!isAdmin && account.OwnerId != userId)
                throw new ForbiddenException("You do not own this account.");

            account.Balance += request.Amount;

            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = account.Id,
                Type = isAdmin ? TransactionType.BankFunding : TransactionType.Deposit,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                Note = request.Note
            };

            _context.Transactions.Add(tx);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OperationResponse(tx.Id, tx.CreatedAt);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OperationResponse> WithdrawAsync(WithdrawRequest request, string userId)
    {
        if (request.Amount <= 0)
            throw new AppException("Amount must be positive.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM \"Accounts\" WHERE \"AccountNumber\" = {0} FOR UPDATE", request.AccountNumber);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.AccountNumber);

            if (account == null)
                throw new NotFoundException("Account not found.");

            if (account.OwnerId != userId)
                throw new ForbiddenException("You do not own this account.");

            if (account.Balance < request.Amount)
                throw new AppException("Insufficient balance.");

            account.Balance -= request.Amount;

            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = account.Id,
                Type = TransactionType.Withdraw,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                Note = request.Note
            };

            _context.Transactions.Add(tx);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OperationResponse(tx.Id, tx.CreatedAt);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static string GenerateAccountNumber()
    {
        var random = new Random();
        return string.Concat(Enumerable.Range(0, 10).Select(_ => random.Next(0, 10)));
    }
}
