using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Month03.Payment.Domain.Entities;
using Month03.Payment.Domain.Enums;

namespace Month03.Payment.Infrastructure.DbContext;

public static class ApplicationDbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken = default)
    {
        // IMPORTANT:
        // Do NOT use EnsureCreated() when you use Migrations (db.Database.Migrate()).
        // EnsureCreated bypasses migrations and can cause schema issues.

        if (await userManager.Users.AnyAsync(cancellationToken))
            return; // already seeded

        const string demoPassword = "Password123!";

        // Demo users
        var demoUser1 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "demo1@bank.local",
            Email = "demo1@bank.local",
            EmailConfirmed = true
        };

        var demoUser2 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "demo2@bank.local",
            Email = "demo2@bank.local",
            EmailConfirmed = true
        };

        var r1 = await userManager.CreateAsync(demoUser1, demoPassword);
        if (!r1.Succeeded)
            throw new InvalidOperationException("Failed to create demoUser1: " +
                string.Join("; ", r1.Errors.Select(e => $"{e.Code}: {e.Description}")));

        var r2 = await userManager.CreateAsync(demoUser2, demoPassword);
        if (!r2.Succeeded)
            throw new InvalidOperationException("Failed to create demoUser2: " +
                string.Join("; ", r2.Errors.Select(e => $"{e.Code}: {e.Description}")));

        // Demo accounts (RowVersion must not be null)
        var account1 = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "CHK-1001",
            Balance = 1000m,
            OwnerId = demoUser1.Id,
            RowVersion = Array.Empty<byte>() // ✅ fix not-null RowVersion
        };

        var account2 = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "CHK-2001",
            Balance = 500m,
            OwnerId = demoUser2.Id,
            RowVersion = Array.Empty<byte>() // ✅ fix not-null RowVersion
        };

        await dbContext.Accounts.AddRangeAsync(new[] { account1, account2 }, cancellationToken);

        var now = DateTime.UtcNow;

        var tx1 = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = account1.Id,
            Amount = 1000m,
            Type = TransactionType.Deposit,
            CreatedAt = now.AddDays(-1)
        };

        var tx2 = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = account2.Id,
            Amount = 500m,
            Type = TransactionType.Deposit,
            CreatedAt = now.AddDays(-1)
        };

        await dbContext.Transactions.AddRangeAsync(new[] { tx1, tx2 }, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
