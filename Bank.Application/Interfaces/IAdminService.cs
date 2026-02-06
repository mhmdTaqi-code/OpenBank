using Bank.Application.DTOs;

namespace Bank.Application.Interfaces;

public interface IAdminService
{
    Task<FundResponse> FundAccountAsync(FundRequest request);
}
