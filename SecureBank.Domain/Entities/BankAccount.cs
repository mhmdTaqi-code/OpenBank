using SecureBank.Domain.Enums;

namespace SecureBank.Domain.Entities;

public class BankAccount
{
    public Guid Id { get; set; }
    public Guid CustomerProfileId { get; set; }
    public string OwnerUserId { get; set; } = null!;
    public string IBAN { get; set; } = null!;
    public AccountType AccountType { get; set; }
    public decimal Balance { get; set; }
    public bool IsPrimary { get; set; }
    public Guid? ParentAccountId { get; set; }
    public DateTime CreatedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    public CustomerProfile CustomerProfile { get; set; } = null!;
    public BankAccount? ParentAccount { get; set; }
}
