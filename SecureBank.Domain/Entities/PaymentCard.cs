namespace SecureBank.Domain.Entities;

public class PaymentCard
{
    public Guid Id { get; set; }
    public Guid BankAccountId { get; set; }
    public string CardHolderName { get; set; } = null!;
    public string CardNumberLast4 { get; set; } = null!;
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public string BillingAddress { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public BankAccount BankAccount { get; set; } = null!;
}
