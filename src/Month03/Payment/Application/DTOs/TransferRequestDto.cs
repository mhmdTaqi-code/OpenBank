namespace Month03.Payment.Application.DTOs;

public class TransferRequestDto
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
}

