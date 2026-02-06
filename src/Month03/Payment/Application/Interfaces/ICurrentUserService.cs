namespace Month03.Payment.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
}

