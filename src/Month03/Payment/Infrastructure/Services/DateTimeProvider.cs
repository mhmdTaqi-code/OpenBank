using Month03.Payment.Application.Interfaces;

namespace Month03.Payment.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

