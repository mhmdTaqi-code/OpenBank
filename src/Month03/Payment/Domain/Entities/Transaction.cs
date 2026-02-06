using Month03.Payment.Domain.Enums;

namespace Month03.Payment.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }
    public Account Account { get; set; } = default!;

    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }

    public DateTime CreatedAt { get; set; }
}

