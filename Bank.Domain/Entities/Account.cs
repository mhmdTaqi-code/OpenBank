namespace Bank.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public uint RowVersion { get; set; }

    public AppUser Owner { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
