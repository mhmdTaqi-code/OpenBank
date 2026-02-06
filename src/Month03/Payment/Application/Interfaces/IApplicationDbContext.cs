using Microsoft.EntityFrameworkCore;
using Month03.Payment.Domain.Entities;

namespace Month03.Payment.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Account> Accounts { get; }
    DbSet<Transaction> Transactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

