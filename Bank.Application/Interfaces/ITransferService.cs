using Bank.Application.DTOs;

namespace Bank.Application.Interfaces;

public interface ITransferService
{
    Task<TransferResponse> TransferAsync(TransferRequest request, string userId);
}
