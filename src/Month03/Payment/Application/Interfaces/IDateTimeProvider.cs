namespace Month03.Payment.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

