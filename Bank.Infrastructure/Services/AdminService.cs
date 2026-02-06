using Bank.Application.DTOs;
using Bank.Application.Exceptions;
using Bank.Application.Interfaces;
using Bank.Domain.Entities;
using Bank.Domain.Enums;
using Bank.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly BankDbContext _context;

    public AdminService(BankDbContext context)
    {
        _context = context;
    }

    public async Task<FundResponse> FundAccountAsync(FundRequest request)
    {
        if (request.Amount <= 0)
            throw new AppException("Funding amount must be positive.");

        await using var dbTransaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM \"Accounts\" WHERE \"AccountNumber\" = {0} FOR UPDATE", request.ToAccountNumber);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.ToAccountNumber);

            if (account == null)
                throw new NotFoundException("Target account not found.");

            var referenceId = Guid.NewGuid();

            account.Balance += request.Amount;

            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = account.Id,
                Type = TransactionType.BankFunding,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                ReferenceId = referenceId,
                CounterpartyAccountNumber = "BANK_SOURCE",
                Note = request.Note
            };

            _context.Transactions.Add(tx);
            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            return new FundResponse(referenceId, tx.CreatedAt);
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }
    }
}
