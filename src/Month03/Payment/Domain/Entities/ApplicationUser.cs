using Microsoft.AspNetCore.Identity;

namespace Month03.Payment.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

