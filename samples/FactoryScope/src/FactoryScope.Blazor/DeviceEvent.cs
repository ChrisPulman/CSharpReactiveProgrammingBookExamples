namespace FactoryScope.Blazor;

public sealed record DeviceEvent(string DeviceId, string Message, string Severity, DateTimeOffset Timestamp);
