using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureBank.Application.Common.Interfaces;
using SecureBank.Domain.Entities;
using SecureBank.Domain.Enums;

namespace SecureBank.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<KycApplication> KycApplications => Set<KycApplication>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<PaymentCard> PaymentCards => Set<PaymentCard>();
    public DbSet<TreasuryAccount> TreasuryAccounts => Set<TreasuryAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<EmployeePayrollProfile> EmployeePayrollProfiles => Set<EmployeePayrollProfile>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CustomerProfile>(e =>
        {
            e.ToTable("customer_profiles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.NationalIdNumber).HasColumnName("national_id_number");
            e.Property(x => x.Status).HasColumnName("status").HasConversion<int>();
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        builder.Entity<KycApplication>(e =>
        {
            e.ToTable("kyc_applications");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.PhoneNumber).HasColumnName("phone_number");
            e.Property(x => x.NationalIdNumber).HasColumnName("national_id_number");
            e.Property(x => x.RequestedPrimaryAccountType).HasColumnName("requested_primary_account_type").HasConversion<int>();
            e.Property(x => x.NationalIdImagePath).HasColumnName("national_id_image_path");
            e.Property(x => x.ResidenceCardImagePath).HasColumnName("residence_card_image_path");
            e.Property(x => x.Status).HasColumnName("status").HasConversion<int>();
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            e.Property(x => x.ReviewedAt).HasColumnName("reviewed_at");
            e.Property(x => x.ReviewedByAdminId).HasColumnName("reviewed_by_admin_id");
            e.Property(x => x.RejectionReason).HasColumnName("rejection_reason");
            e.HasIndex(x => x.UserId).HasFilter("status = 0").IsUnique(); // Pending = 0
        });

        builder.Entity<BankAccount>(e =>
        {
            e.ToTable("bank_accounts", t => t.HasCheckConstraint("CK_bank_accounts_balance", "balance >= 0"));
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CustomerProfileId).HasColumnName("customer_profile_id");
            e.Property(x => x.OwnerUserId).HasColumnName("owner_user_id");
            e.Property(x => x.IBAN).HasColumnName("iban");
            e.Property(x => x.AccountType).HasColumnName("account_type").HasConversion<int>();
            e.Property(x => x.Balance).HasColumnName("balance").HasPrecision(18, 2);
            e.Property(x => x.IsPrimary).HasColumnName("is_primary");
            e.Property(x => x.ParentAccountId).HasColumnName("parent_account_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.HasIndex(x => x.IBAN).IsUnique();
            e.HasOne(x => x.CustomerProfile).WithMany().HasForeignKey(x => x.CustomerProfileId);
            e.HasOne(x => x.ParentAccount).WithMany().HasForeignKey(x => x.ParentAccountId);
        });

        builder.Entity<PaymentCard>(e =>
        {
            e.ToTable("payment_cards");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BankAccountId).HasColumnName("bank_account_id");
            e.Property(x => x.CardHolderName).HasColumnName("card_holder_name");
            e.Property(x => x.CardNumberLast4).HasColumnName("card_number_last4");
            e.Property(x => x.ExpMonth).HasColumnName("exp_month");
            e.Property(x => x.ExpYear).HasColumnName("exp_year");
            e.Property(x => x.BillingAddress).HasColumnName("billing_address");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.HasOne(x => x.BankAccount).WithMany().HasForeignKey(x => x.BankAccountId);
        });

        builder.Entity<TreasuryAccount>(e =>
        {
            e.ToTable("treasury_accounts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Balance).HasColumnName("balance").HasPrecision(18, 2);
            e.Property(x => x.Currency).HasColumnName("currency");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        builder.Entity<Transaction>(e =>
        {
            e.ToTable("transactions", t => t.HasCheckConstraint("CK_transactions_amount", "amount > 0"));
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Type).HasColumnName("type").HasConversion<int>();
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.FromAccountId).HasColumnName("from_account_id");
            e.Property(x => x.ToAccountId).HasColumnName("to_account_id");
            e.Property(x => x.CounterpartyIban).HasColumnName("counterparty_iban");
            e.Property(x => x.Note).HasColumnName("note");
            e.Property(x => x.ReferenceId).HasColumnName("reference_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
        });

        builder.Entity<EmployeePayrollProfile>(e =>
        {
            e.ToTable("employee_payroll_profiles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BankAccountId).HasColumnName("bank_account_id");
            e.Property(x => x.MonthlySalary).HasColumnName("monthly_salary").HasPrecision(18, 2);
            e.Property(x => x.PayDayOfMonth).HasColumnName("pay_day_of_month");
            e.Property(x => x.NextRunAt).HasColumnName("next_run_at");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasOne(x => x.BankAccount).WithMany().HasForeignKey(x => x.BankAccountId);
        });

        // Identity tables: aspnetusers, aspnetroles, etc.
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUser>(e => e.ToTable("aspnetusers"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(e => e.ToTable("aspnetroles"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(e => e.ToTable("aspnetuserroles"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(e => e.ToTable("aspnetuserclaims"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(e => e.ToTable("aspnetuserlogins"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(e => e.ToTable("aspnetusertokens"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(e => e.ToTable("aspnetroleclaims"));
    }
}
