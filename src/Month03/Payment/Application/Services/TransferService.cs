using Microsoft.EntityFrameworkCore;
using Month03.Payment.Application.DTOs;
using Month03.Payment.Application.Interfaces;
using Month03.Payment.Domain.Entities;
using Month03.Payment.Domain.Enums;

namespace Month03.Payment.Application.Services;

public class TransferService
{
    private readonly IApplicationDbContext _db;
    private readonly IUnitOfWork _uow;
    private readonly IDateTimeProvider _clock;

    public TransferService(
        IApplicationDbContext db,
        IUnitOfWork uow,
        IDateTimeProvider clock)
    {
        _db = db;
        _uow = uow;
        _clock = clock;
    }

    public async Task<TransferResultDto> TransferAsync(TransferRequestDto request, Guid currentUserId, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(request.Amount));

        if (request.FromAccountId == request.ToAccountId)
            throw new ArgumentException("Cannot transfer to the same account.");

        using var tx = await _uow.BeginTransactionAsync(cancellationToken);

        try
        {
            var fromAccount = await _db.Accounts
                .Where(a => a.Id == request.FromAccountId && a.OwnerId == currentUserId)
                .SingleOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("Source account not found or not owned by current user.");

            var toAccount = await _db.Accounts
                .Where(a => a.Id == request.ToAccountId)
                .SingleOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("Destination account not found.");

            if (fromAccount.Balance < request.Amount)
                throw new InvalidOperationException("Insufficient balance.");

            fromAccount.Balance -= request.Amount;
            toAccount.Balance += request.Amount;

            if (fromAccount.Balance < 0m)
                throw new InvalidOperationException("Balance cannot be negative.");

            var now = _clock.UtcNow;

            var debitTx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = fromAccount.Id,
                Amount = -request.Amount,
                Type = TransactionType.TransferOut,
                CreatedAt = now
            };

            var creditTx = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = toAccount.Id,
                Amount = request.Amount,
                Type = TransactionType.TransferIn,
                CreatedAt = now
            };

            await _db.Transactions.AddAsync(debitTx, cancellationToken);
            await _db.Transactions.AddAsync(creditTx, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);
            await _uow.CommitAsync(cancellationToken);

            return new TransferResultDto
            {
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                FromBalance = fromAccount.Balance,
                ToBalance = toAccount.Balance
            };
        }
        catch
        {
            await _uow.RollbackAsync(cancellationToken);
            throw;
        }
    }
}

