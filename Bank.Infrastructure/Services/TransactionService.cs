using Bank.Application.DTOs;
using Bank.Application.Exceptions;
using Bank.Application.Interfaces;
using Bank.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Services;

public class TransactionService : ITransactionService
{
    private readonly BankDbContext _context;

    public TransactionService(BankDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<TransactionResponse>> GetTransactionsAsync(
        Guid accountId, string userId, int page, int pageSize)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId);

        if (account == null)
            throw new NotFoundException("Account not found or you do not have access.");

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionResponse(
                t.Id,
                t.AccountId,
                t.Amount,
                t.Type.ToString(),
                t.CreatedAt,
                t.CounterpartyAccountNumber,
                t.Note
            ))
            .ToListAsync();

        return new PaginatedResponse<TransactionResponse>(items, page, pageSize, totalCount);
    }
}
