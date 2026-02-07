using SecureBank.Domain.Enums;

namespace SecureBank.Domain.Entities;

public class CustomerProfile
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string NationalIdNumber { get; set; } = null!;
    public CustomerProfileStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
