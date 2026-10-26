using System.Reactive.Linq;

namespace BookListings.Streams;

public static class TelemetryPayloads
{
    public static IObservable<TelemetrySample> Parse(IObservable<ReadOnlyMemory<byte>> payloads) =>
        payloads.Select(static payload =>
        {
            ReadOnlySpan<byte> span = payload.Span;
            return TelemetryParser.Parse(span);
        });
}
