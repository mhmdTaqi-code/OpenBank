using Microsoft.EntityFrameworkCore;
using SecureBank.Application.DTOs;
using SecureBank.Application.Exceptions;
using SecureBank.Application.Services;
using SecureBank.Domain.Enums;
using SecureBank.Domain.Entities;
using SecureBank.Infrastructure.Persistence;

namespace SecureBank.Infrastructure.Services;

public class MoneyService : IMoneyService
{
    private readonly ApplicationDbContext _db;

    public MoneyService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task DepositAsync(string userId, DepositRequest request, CancellationToken cancellationToken = default)
    {
        var account = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == request.Iban && a.OwnerUserId == userId, cancellationToken);
        if (account == null) throw new KeyNotFoundException("Account not found.");
        if (request.Amount <= 0) throw new ArgumentException("Amount must be positive.");

        var treasury = await _db.TreasuryAccounts.OrderBy(x => x.Id).FirstAsync(cancellationToken);
        treasury.Balance += request.Amount;
        account.Balance += request.Amount;

        _db.Transactions.Add(new Transaction
        {
            Id = Guid.NewGuid(),
            Type = TransactionType.Deposit,
            Amount = request.Amount,
            FromAccountId = null,
            ToAccountId = account.Id,
            Note = request.Note,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task WithdrawAsync(string userId, WithdrawRequest request, CancellationToken cancellationToken = default)
    {
        var account = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == request.Iban && a.OwnerUserId == userId, cancellationToken);
        if (account == null) throw new KeyNotFoundException("Account not found.");
        if (request.Amount <= 0) throw new ArgumentException("Amount must be positive.");
        if (account.Balance < request.Amount) throw new InvalidOperationException("Insufficient balance.");

        var treasury = await _db.TreasuryAccounts.OrderBy(x => x.Id).FirstAsync(cancellationToken);
        treasury.Balance += request.Amount;
        account.Balance -= request.Amount;

        _db.Transactions.Add(new Transaction
        {
            Id = Guid.NewGuid(),
            Type = TransactionType.Withdraw,
            Amount = request.Amount,
            FromAccountId = account.Id,
            ToAccountId = null,
            Note = request.Note,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task TransferAsync(string userId, TransferRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be positive.");
        var fromIban = (request.FromIban ?? string.Empty).Trim();
        var toIban = (request.ToIban ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(fromIban))
            throw new ArgumentException("From IBAN is required.");
        if (string.IsNullOrWhiteSpace(toIban))
            throw new ArgumentException("To IBAN is required.");
        if (string.Equals(fromIban, toIban, StringComparison.OrdinalIgnoreCase))
            throw new ConflictException("Source and destination IBAN cannot be the same.");

        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            var fromAccount = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == fromIban && a.OwnerUserId == userId, cancellationToken);
            if (fromAccount == null)
                throw new ForbiddenException("Source account not found or you do not own it.");

            var toAccount = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == toIban, cancellationToken);
            if (toAccount == null)
                throw new KeyNotFoundException("Destination account not found for the given IBAN.");

            if (fromAccount.Balance < request.Amount)
                throw new ConflictException("Insufficient balance.");

            var refId = Guid.NewGuid();
            var now = DateTime.UtcNow;

            fromAccount.Balance -= request.Amount;
            toAccount.Balance += request.Amount;

            _db.Transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Type = TransactionType.TransferOut,
                Amount = request.Amount,
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                CounterpartyIban = toAccount.IBAN,
                ReferenceId = refId,
                Note = request.Note,
                CreatedAt = now,
                CreatedByUserId = userId
            });
            _db.Transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Type = TransactionType.TransferIn,
                Amount = request.Amount,
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                CounterpartyIban = fromAccount.IBAN,
                ReferenceId = refId,
                Note = request.Note,
                CreatedAt = now,
                CreatedByUserId = userId
            });
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new ConflictException("Account was modified by another operation. Please retry.");
        }
    }
}
