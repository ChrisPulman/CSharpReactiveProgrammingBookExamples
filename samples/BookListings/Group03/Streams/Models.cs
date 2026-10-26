using System.Buffers.Binary;
using System.Text.Json;

namespace BookListings.Streams;

public readonly record struct TemperatureSample(string DeviceId, long Ticks, double Celsius);
public readonly record struct PressureReading(string DeviceId, double Bar, long TimestampTicks);
public sealed record DeviceReading(string DeviceId, double Value, DateTimeOffset LastSeenUtc, bool IsOnline = true, bool IsValid = true);
public sealed record PumpSummary(string DeviceId, double Value);
public sealed record TelemetrySample(string DeviceId, double Value);
public sealed record RawMessage(ReadOnlyMemory<byte> Payload);
public sealed record DeviceSnapshot(string DeviceId, string Site, string Line, string Cell, long Sequence, double Value, bool IsUsable = true)
{
    public static DeviceSnapshot Parse(ReadOnlyMemory<byte> payload) =>
        JsonSerializer.Deserialize<DeviceSnapshot>(payload.Span) ?? throw new JsonException("Missing snapshot.");
}
public sealed class DeviceRow : IDisposable
{
    public DeviceRow(string deviceId, string displayName, double value, DateTimeOffset lastSeenUtc) =>
        (DeviceId, DisplayName, Value, LastSeenUtc) = (deviceId, displayName, value, lastSeenUtc);
    public DeviceRow(DeviceReading reading) : this(reading.DeviceId, reading.DeviceId, reading.Value, reading.LastSeenUtc) { }
    public string DeviceId { get; }
    public string DisplayName { get; }
    public double Value { get; }
    public DateTimeOffset LastSeenUtc { get; }
    public bool IsDisposed { get; private set; }
    public void Dispose() => IsDisposed = true;
}
public static class TelemetryParser
{
    public static TelemetrySample Parse(ReadOnlySpan<byte> payload) =>
        JsonSerializer.Deserialize<TelemetrySample>(payload) ?? throw new JsonException("Missing telemetry.");
}
public sealed record DecodedFrame(ushort TransactionId, byte[] Payload);
public static class FrameDecoder
{
    public static DecodedFrame Decode(ReadOnlySpan<byte> frame) =>
        new(BinaryPrimitives.ReadUInt16BigEndian(frame), frame[2..].ToArray());
}
