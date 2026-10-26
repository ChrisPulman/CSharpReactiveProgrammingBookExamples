using System.Buffers.Binary;
using System.Reactive.Linq;

namespace BookListings.Streams;

public static class ModbusHeaders
{
    public static bool TryReadModbusHeader(ReadOnlySpan<byte> frame, out ushort transactionId)
    {
        transactionId = 0;
        if (frame.Length < 2) return false;
        Span<byte> scratch = stackalloc byte[2];
        frame[..2].CopyTo(scratch);
        transactionId = BinaryPrimitives.ReadUInt16BigEndian(scratch);
        return true;
    }

    public static IObservable<ushort> TransactionIds(IObservable<ReadOnlyMemory<byte>> frames) => frames
        .Select(static frame => TryReadModbusHeader(frame.Span, out var id) ? id : (ushort)0)
        .Where(static id => id != 0);
}
