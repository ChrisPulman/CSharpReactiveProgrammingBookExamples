using ReactiveUI.Primitives.Extensions.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
public enum Quality { Bad, Good }
public sealed record DeviceChange(string Tag, double Value, DateTimeOffset Timestamp, Quality Quality);
public sealed record DeviceSnapshot(string Tag, double Value, DateTimeOffset Timestamp);
public static class SnapshotPipeline
{
    public static IObservable<DeviceSnapshot> Create(IObservable<DeviceChange> changes, IScheduler scheduler) =>
        changes.WhereSelect(static change => change.Quality == Quality.Good,
                static change => new DeviceSnapshot(change.Tag, change.Value, change.Timestamp))
            .DetectStale(TimeSpan.FromSeconds(10), scheduler)
            .WhereSelect(static stale => !stale.IsStale, static stale => stale.Update ?? throw new InvalidOperationException("Fresh snapshot has no update"))
            .RetryWithBackoff(maxRetries: 5, initialDelay: TimeSpan.FromMilliseconds(200),
                backoffFactor: 2.0, maxDelay: TimeSpan.FromSeconds(5), scheduler: scheduler);
}



