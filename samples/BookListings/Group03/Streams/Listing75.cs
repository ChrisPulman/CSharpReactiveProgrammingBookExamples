using System.Reactive.Linq;

namespace BookListings.Streams;

public static class FileLines
{
    public static IObservable<string> ReadLines(string path) =>
        Observable.Create<string>(async (observer, cancellationToken) =>
        {
            using (var reader = File.OpenText(path))
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    string? line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
                    if (line is null) break;
                    observer.OnNext(line);
                }
            }
            observer.OnCompleted();
        });
}
