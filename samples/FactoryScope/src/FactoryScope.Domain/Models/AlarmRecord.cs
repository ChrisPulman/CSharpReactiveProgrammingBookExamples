namespace FactoryScope.Domain.Models;

public sealed record AlarmRecord(
    string AlarmId,
    string DeviceId,
    string Severity,
    string Message,
    bool IsActive,
    DateTimeOffset RaisedAt,
    DateTimeOffset? ClearedAt = null);
