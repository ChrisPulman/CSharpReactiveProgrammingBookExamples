namespace FactoryScope.Domain.Interfaces;

public interface ISystemClock
{
    DateTimeOffset UtcNow { get; }
}
