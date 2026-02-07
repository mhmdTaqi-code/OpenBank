namespace SecureBank.Domain.Entities;

public class EmployeePayrollProfile
{
    public Guid Id { get; set; }
    public Guid BankAccountId { get; set; }
    public decimal MonthlySalary { get; set; }
    public int PayDayOfMonth { get; set; }
    public DateTime NextRunAt { get; set; }
    public bool IsActive { get; set; }

    public BankAccount BankAccount { get; set; } = null!;
}
