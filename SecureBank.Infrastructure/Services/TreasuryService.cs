using Microsoft.EntityFrameworkCore;
using SecureBank.Application.DTOs;
using SecureBank.Application.Services;
using SecureBank.Domain.Enums;
using SecureBank.Domain.Entities;
using SecureBank.Infrastructure.Persistence;

namespace SecureBank.Infrastructure.Services;

public class TreasuryService : ITreasuryService
{
    private readonly ApplicationDbContext _db;

    public TreasuryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TreasuryBalanceDto> GetBalanceAsync(CancellationToken cancellationToken = default)
    {
        var t = await _db.TreasuryAccounts.OrderBy(x => x.Id).FirstAsync(cancellationToken);
        return new TreasuryBalanceDto(t.Balance, t.Currency);
    }

    public async Task FundAccountAsync(string toIban, decimal amount, string? note, string adminUserId, CancellationToken cancellationToken = default)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        var treasury = await _db.TreasuryAccounts.OrderBy(x => x.Id).FirstAsync(cancellationToken);
        if (treasury.Balance < amount) throw new InvalidOperationException("Insufficient treasury balance.");

        var toAccount = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == toIban, cancellationToken);
        if (toAccount == null) throw new KeyNotFoundException("Destination account not found.");

        treasury.Balance -= amount;
        toAccount.Balance += amount;
        _db.Transactions.Add(new Transaction
        {
            Id = Guid.NewGuid(),
            Type = TransactionType.AdminFund,
            Amount = amount,
            FromAccountId = null,
            ToAccountId = toAccount.Id,
            Note = note,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = adminUserId
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
