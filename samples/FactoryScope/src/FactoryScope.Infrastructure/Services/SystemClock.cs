using FactoryScope.Domain.Interfaces;

namespace FactoryScope.Infrastructure.Services;

public sealed class SystemClock : ISystemClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
