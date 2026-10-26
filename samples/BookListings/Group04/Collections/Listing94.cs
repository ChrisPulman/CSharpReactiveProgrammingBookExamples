using System.Reactive.Linq;

namespace BookListings.Collections;

public static class PayloadChunker
{
    public const int MaxChunkBytes = 64 * 1024;

    public static IObservable<ReadOnlyMemory<byte>> Split(IObservable<ReadOnlyMemory<byte>> payloads) =>
        payloads.SelectMany(static payload => Chunk(payload, MaxChunkBytes));

    public static IEnumerable<ReadOnlyMemory<byte>> Chunk(ReadOnlyMemory<byte> payload, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        for (int offset = 0; offset < payload.Length; offset += size)
            yield return payload.Slice(offset, Math.Min(size, payload.Length - offset));
    }
}

public sealed class PayloadChunkerTests
{
    [Test]
    public async Task Listing94_SlicesSharePayloadAndPreserveTail()
    {
        var payload = new byte[PayloadChunker.MaxChunkBytes + 3];
        payload[^1] = 42;
        IObservable<ReadOnlyMemory<byte>> payloads = Observable.Return<ReadOnlyMemory<byte>>(payload);
        IObservable<ReadOnlyMemory<byte>> chunks = PayloadChunker.Split(payloads);
        ReadOnlyMemory<byte>[] result = await chunks.ToArray();
        await Assert.That(result.Length).IsEqualTo(2);
        await Assert.That(result[0].Length).IsEqualTo(PayloadChunker.MaxChunkBytes);
        await Assert.That(result[1].Length).IsEqualTo(3);
        payload[^1] = 99;
        await Assert.That(result[1].Span[^1]).IsEqualTo((byte)99);
    }
}
