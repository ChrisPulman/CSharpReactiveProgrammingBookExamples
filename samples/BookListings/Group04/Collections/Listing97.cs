using System.IO.Compression;
using System.Reactive;
using System.Reactive.Linq;

namespace BookListings.Collections;

public sealed record CompressionJob(string InputPath, string OutputPath);

public static class TelemetryCompression
{
    public static IObservable<Unit> Compress(IObservable<CompressionJob> files) => files
        .Select(file => Observable.FromAsync(async cancellationToken =>
        {
            await using FileStream input = File.OpenRead(file.InputPath);
            await using FileStream output = File.Create(file.OutputPath);
            await using var brotli = new BrotliStream(output, CompressionLevel.Fastest);
            await input.CopyToAsync(brotli, cancellationToken).ConfigureAwait(false);
            return Unit.Default;
        }))
        .Merge(maxConcurrent: 2);
}

public sealed class TelemetryCompressionTests
{
    [Test]
    public async Task Listing97_CompressedFilesRoundTrip()
    {
        string input = Path.GetTempFileName();
        string output = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(input, "pressure=42;pressure=43");
            Unit[] completed = await TelemetryCompression.Compress(
                Observable.Return(new CompressionJob(input, output))).ToArray();
            await Assert.That(completed.Length).IsEqualTo(1);
            await using var file = File.OpenRead(output);
            await using var brotli = new BrotliStream(file, CompressionMode.Decompress);
            using var reader = new StreamReader(brotli);
            await Assert.That(await reader.ReadToEndAsync()).IsEqualTo("pressure=42;pressure=43");
        }
        finally { File.Delete(input); File.Delete(output); }
    }
}
