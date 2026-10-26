namespace FactoryScope.Domain.Models;

public sealed record DeviceHealth(
    string DeviceId,
    bool IsOnline,
    bool IsStale,
    DateTimeOffset LastUpdated,
    string StatusText);
