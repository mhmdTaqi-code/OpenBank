namespace Month03.Payment.Application.DTOs;

public class TransferResultDto
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal FromBalance { get; set; }
    public decimal ToBalance { get; set; }
}

