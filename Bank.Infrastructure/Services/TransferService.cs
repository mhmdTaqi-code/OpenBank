using Bank.Application.DTOs;
using Bank.Application.Exceptions;
using Bank.Application.Interfaces;
using Bank.Domain.Entities;
using Bank.Domain.Enums;
using Bank.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ConflictException = Bank.Application.Exceptions.ConflictException;

namespace Bank.Infrastructure.Services;

public class TransferService : ITransferService
{
    private readonly BankDbContext _context;

    public TransferService(BankDbContext context)
    {
        _context = context;
    }

    public async Task<TransferResponse> TransferAsync(TransferRequest request, string userId)
    {
        if (request.Amount <= 0)
            throw new AppException("Transfer amount must be positive.");

        await using var dbTransaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM \"Accounts\" WHERE \"Id\" = {0} FOR UPDATE", request.FromAccountId);

            var senderAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == request.FromAccountId);

            if (senderAccount == null)
                throw new NotFoundException("Sender account not found.");

            if (senderAccount.OwnerId != userId)
                throw new ForbiddenException("You do not own this account.");

            if (senderAccount.Balance < request.Amount)
                throw new AppException("Insufficient balance.");

            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM \"Accounts\" WHERE \"AccountNumber\" = {0} FOR UPDATE", request.ToAccountNumber);

            var receiverAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.ToAccountNumber);

            if (receiverAccount == null)
                throw new NotFoundException("Receiver account not found.");

            if (senderAccount.Id == receiverAccount.Id)
                throw new AppException("Cannot transfer to the same account.");

            var referenceId = Guid.NewGuid();

            senderAccount.Balance -= request.Amount;
            receiverAccount.Balance += request.Amount;

            var senderTx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = senderAccount.Id,
                Type = TransactionType.TransferOut,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                ReferenceId = referenceId,
                CounterpartyAccountNumber = receiverAccount.AccountNumber,
                Note = request.Note
            };

            var receiverTx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = receiverAccount.Id,
                Type = TransactionType.TransferIn,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                ReferenceId = referenceId,
                CounterpartyAccountNumber = senderAccount.AccountNumber,
                Note = request.Note
            };

            _context.Transactions.AddRange(senderTx, receiverTx);
            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            return new TransferResponse(referenceId, "Completed", senderTx.CreatedAt);
        }
        catch (DbUpdateConcurrencyException)
        {
            await dbTransaction.RollbackAsync();
            throw new ConflictException("A concurrent operation modified this account. Please retry.");
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }
    }
}
