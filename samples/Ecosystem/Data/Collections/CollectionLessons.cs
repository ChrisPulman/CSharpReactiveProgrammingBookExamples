using DynamicData;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Book.Data;

public sealed record Reading(string Tag, double Value, bool Good, long Sequence);

public static class CollectionLessons
{
    public static int DynamicCache()
    {
        using var source = new SourceCache<Reading, string>(r => r.Tag);
        using var valid = source.Connect().Filter(r => r.Good).AsObservableCache();
        source.Edit(edit =>
        {
            edit.AddOrUpdate(new Reading("temperature", 21, true, 1));
            edit.AddOrUpdate(new Reading("temperature", 22, true, 2));
            edit.AddOrUpdate(new Reading("pressure", 0, false, 1));
        });
        return valid.Count;
    }

    public static int LeanList()
    {
        using var source = new global::ReactiveList.Collections.ReactiveList<int>();
        using var subscription = source.Stream.Subscribe(new ActionObserver<global::ReactiveList.Core.CacheNotify<int>>(_ => { }));
        source.Add(10);
        source.AddRange([20, 30]);
        return source.Count;
    }

    public static int ReactiveList()
    {
        using var source = new global::ReactiveList.Reactive.Collections.ReactiveList<int>();
        using var subscription = source.Stream.Subscribe(_ => { });
        source.Add(10);
        source.AddRange([20, 30]);
        return source.Count;
    }

    public static Reading[] Telemetry()
    {
        using var ingress = new Subject<Reading>();
        using var cache = new SourceCache<Reading, string>(r => r.Tag);
        using var subscription = ingress.Where(r => r.Good)
            .Subscribe(r => cache.AddOrUpdate(r));
        ingress.OnNext(new Reading("temperature", 21, true, 1));
        ingress.OnNext(new Reading("temperature", 0, false, 2));
        ingress.OnNext(new Reading("temperature", 23, true, 3));
        ingress.OnCompleted();
        return cache.Items.ToArray();
    }

    public static double PreserveLatestSequence(IEnumerable<Reading> readings)
    {
        using var cache = new SourceCache<Reading, string>(r => r.Tag);
        foreach (var reading in readings)
        {
            var previous = cache.Lookup(reading.Tag);
            if (reading.Good && (!previous.HasValue || reading.Sequence > previous.Value.Sequence))
            {
                cache.AddOrUpdate(reading);
            }
        }

        return cache.Items.Single().Value;
    }

    public static int LeanDetach()
    {
        using var source = new global::ReactiveList.Collections.ReactiveList<int>();
        var notifications = 0;
        var subscription = source.Stream.Subscribe(new ActionObserver<global::ReactiveList.Core.CacheNotify<int>>(_ => notifications++));
        source.Add(1);
        subscription.Dispose();
        var before = notifications;
        source.Add(2);
        return notifications - before;
    }
}

internal sealed class ActionObserver<T>(Action<T> action) : IObserver<T>
{
    public void OnNext(T value) => action(value);
    public void OnError(Exception error) => throw error;
    public void OnCompleted() { }
}
