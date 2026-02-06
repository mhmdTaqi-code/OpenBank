using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Month03.Payment.Application.Interfaces;
using Month03.Payment.Domain.Entities;

namespace Month03.Payment.Infrastructure.DbContext;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("Users");
        });

        builder.Entity<Account>(b =>
        {
            b.ToTable("Accounts");
            b.HasKey(a => a.Id);

            b.Property(a => a.AccountNumber)
                .IsRequired()
                .HasMaxLength(32);

            b.HasIndex(a => a.AccountNumber).IsUnique();

            b.Property(a => a.Balance)
                .HasPrecision(18, 2)
                .IsRequired();

            b.Property(a => a.RowVersion)
                .IsRowVersion();

            b.HasOne(a => a.Owner)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Transaction>(b =>
        {
            b.ToTable("Transactions");
            b.HasKey(t => t.Id);

            b.Property(t => t.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            b.Property(t => t.Type)
                .HasConversion<string>()
                .IsRequired();

            b.Property(t => t.CreatedAt)
                .IsRequired();

            b.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

