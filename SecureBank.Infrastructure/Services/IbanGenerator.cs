using SecureBank.Application.Common.Interfaces;
using SecureBank.Infrastructure.Persistence;

namespace SecureBank.Infrastructure.Services;

public class IbanGenerator : IIbanGenerator
{
    private readonly ApplicationDbContext _db;

    public IbanGenerator(ApplicationDbContext db)
    {
        _db = db;
    }

    public string Generate()
    {
        const string prefix = "SB";
        string candidate;
        do
        {
            var num = Guid.NewGuid().ToString("N")[..20];
            candidate = prefix + num;
        } while (_db.BankAccounts.Any(a => a.IBAN == candidate));

        return candidate;
    }
}
