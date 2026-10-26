using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.Streams;

public static class Freshness
{
    public static IObservable<bool> Observe(IObservable<Unit> heartbeats, IScheduler scheduler,
        TimeSpan timeout) => Observable.Switch(heartbeats
        .Select(_ => Observable.Return(true)
            .Concat(Observable.Timer(timeout, scheduler).Select(_ => false))))
        .StartWith(false)
        .DistinctUntilChanged();
}
