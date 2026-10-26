using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;

namespace Services.Pipeline;

public static class DemoScript
{
    public static async Task RunAsync(TextWriter output)
    {
        using var handler = new DemoHttpHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://catalog.example.test") };
        using var cache = new InMemoryBlobCache(ImmediateScheduler.Instance, new SystemJsonSerializer());
        using var resolver = Composition.Create(http, cache, () => DateTimeOffset.UtcNow);
        using var pipeline = resolver.GetService<CatalogPipeline>() ?? throw new InvalidOperationException("Missing pipeline registration.");
        using var subscription = pipeline.State.Subscribe(state => output.WriteLine($"{state.Status}: {state.Item?.Name}"));
        await pipeline.RefreshAsync(1).ConfigureAwait(false);
        handler.Offline = true;
        await pipeline.RefreshAsync(1).ConfigureAwait(false);
    }
}
