using System.IO.MemoryMappedFiles;
using System.Reactive.Linq;

namespace BookListings.Collections;

public sealed class MappedTelemetryFile : IDisposable
{
    private readonly MemoryMappedFile _file;
    private readonly MemoryMappedViewAccessor _view;

    public MappedTelemetryFile(string path)
    {
        _file = MemoryMappedFile.CreateFromFile(path, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
        try { _view = _file.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read); }
        catch { _file.Dispose(); throw; }
    }

    public byte ReadByte(long offset) => _view.ReadByte(offset);
    public void Dispose() { _view.Dispose(); _file.Dispose(); }

    public static IObservable<byte> Read(string path, int count) => Observable.Using(
        () => new MappedTelemetryFile(path),
        mapped => Observable.Range(0, count).Select(offset => mapped.ReadByte(offset)));
}

public sealed class MappedTelemetryFileTests
{
    [Test]
    public async Task Listing95_UsingReadsAndReleasesMapping()
    {
        string path = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(path, [10, 20, 30]);
            IObservable<byte> bytes = MappedTelemetryFile.Read(path, 3);
            byte[] result = await bytes.ToArray();
            await Assert.That(string.Join(",", result)).IsEqualTo("10,20,30");
            using var exclusive = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            await Assert.That(exclusive.Length).IsEqualTo(3L);
        }
        finally { File.Delete(path); }
    }
}
