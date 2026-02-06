namespace Month03.Payment.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = default!;
    public decimal Balance { get; set; }

    public Guid OwnerId { get; set; }
    public ApplicationUser Owner { get; set; } = default!;

    public byte[] RowVersion { get; set; } = default!;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

