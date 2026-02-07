using Microsoft.EntityFrameworkCore;
using SecureBank.Application.DTOs;
using SecureBank.Application.Exceptions;
using SecureBank.Application.Services;
using SecureBank.Infrastructure.Persistence;

namespace SecureBank.Infrastructure.Services;

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _db;

    public TransactionService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResultDto<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var exists = await _db.BankAccounts.AnyAsync(a => a.Id == accountId && a.OwnerUserId == userId, cancellationToken);
        if (!exists) throw new UnauthorizedAccessException("Account not found or access denied.");

        var query = _db.Transactions.Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionDto(t.Id, (int)t.Type, t.Amount, t.FromAccountId, t.ToAccountId, t.CounterpartyIban, t.Note, t.ReferenceId, t.CreatedAt))
            .ToListAsync(cancellationToken);
        return new PagedResultDto<TransactionDto>(items, total, page, pageSize);
    }

    public async Task<PagedResultDto<TransactionDto>> GetAccountTransactionsByIbanAsync(string iban, string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var account = await _db.BankAccounts.FirstOrDefaultAsync(a => a.IBAN == iban && a.OwnerUserId == userId, cancellationToken);
        if (account == null)
            throw new ForbiddenException("Account not found or access denied.");
        return await GetAccountTransactionsAsync(account.Id, userId, page, pageSize, cancellationToken);
    }
}
