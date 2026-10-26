namespace FactoryScope.Domain.Models;

public sealed record DeviceTelemetry(
    string DeviceId,
    string MetricName,
    double Value,
    DateTimeOffset Timestamp,
    string Quality = "Good");
