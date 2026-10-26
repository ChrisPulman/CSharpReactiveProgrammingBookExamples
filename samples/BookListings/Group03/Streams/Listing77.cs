using System.Buffers;
using System.Reactive.Linq;

namespace BookListings.Streams;

public static class PooledFrames
{
    public static DecodedFrame Decode(ReadOnlyMemory<byte> frame, ArrayPool<byte>? pool = null)
    {
        pool ??= ArrayPool<byte>.Shared;
        byte[] rented = pool.Rent(frame.Length);
        try
        {
            Span<byte> scratch = rented.AsSpan(0, frame.Length);
            frame.Span.CopyTo(scratch);
            // Decode copies the retained payload: no rented memory escapes this method.
            return FrameDecoder.Decode(scratch);
        }
        finally
        {
            pool.Return(rented, clearArray: true);
        }
    }
    public static IObservable<DecodedFrame> Observe(IObservable<ReadOnlyMemory<byte>> frames) =>
        frames.Select(static frame => Decode(frame));
}
