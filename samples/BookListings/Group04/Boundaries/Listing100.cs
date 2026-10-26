using ReactiveUI.Primitives.Async;
using DynamicData;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public static class CollectionBoundary
{
    public static async Task<int> ReadAcrossAsyncBoundary()
    {
        await using var source = ReactiveUI.Primitives.Async.Signals.Signal.Create<int>();
        var value = 0;
        await using var subscription = await source.Values.SubscribeAsync( (item, _) => { value = item; return ValueTask.CompletedTask; });
        await source.OnNextAsync(42, CancellationToken.None);
        return value;
    }

    public static int CountRxPairs()
    {
        using var source = new System.Reactive.Subjects.Subject<int>();
        var pairs = ReactiveUI.Primitives.Extensions.Reactive.ReactiveExtensions.Pairwise(source);
        var count = 0;
        using var subscription = System.ObservableExtensions.Subscribe(pairs, _ => count++);
        source.OnNext(1);
        source.OnNext(2);
        source.OnNext(3);
        return count;
    }

    public static int[] ObserveChanges()
    {
        using var cache = new SourceCache<DeviceSnapshot, string>(static device => device.Tag);
        using var counts = new Signal<int>();
        var changes = new List<int>();
        // DynamicData exposes BCL IObservable<T>; the lean signal consumes that boundary.
        using var output = SubscribeExtensions.Subscribe(counts, changes.Add);
        using var input = cache.Connect().Subscribe(new ChangeObserver(counts));
        cache.AddOrUpdate(new DeviceSnapshot("press", "Packaging", 1));
        cache.AddOrUpdate(new DeviceSnapshot("press", "Packaging", 2));
        return changes.ToArray();
    }

    private sealed class ChangeObserver(Signal<int> counts) : IObserver<IChangeSet<DeviceSnapshot, string>>
    {
        public void OnNext(IChangeSet<DeviceSnapshot, string> value) => counts.OnNext(value.Count);
        public void OnError(Exception error) => throw error;
        public void OnCompleted() { }
    }
}



