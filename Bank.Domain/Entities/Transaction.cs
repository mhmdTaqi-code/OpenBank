using Bank.Domain.Enums;

namespace Bank.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? ReferenceId { get; set; }
    public string? CounterpartyAccountNumber { get; set; }
    public string? Note { get; set; }

    public Account Account { get; set; } = null!;
}
