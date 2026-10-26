using ReactiveUI.Primitives.Extensions.Reactive;
using ReactiveUI.Primitives.Reactive.Signals;
using System.Reactive.Concurrency;

namespace Ecosystem.Primitives;

public static class Compatibility
{
    public static IObservable<ReactiveUI.Primitives.Extensions.Stale<int>> Freshness(IScheduler scheduler) =>
        Signal.Sequence(10, 2).DetectStale(TimeSpan.FromSeconds(3), scheduler);
}
