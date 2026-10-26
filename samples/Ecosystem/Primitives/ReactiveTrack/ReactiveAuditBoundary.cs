using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Reactive;
using System.Reactive.Concurrency;

namespace Ecosystem.Primitives;

public static class ReactiveAuditBoundary
{
    public static IObservableAsync<int> Schedule(IObservableAsync<int> source, IScheduler scheduler) =>
        source.ObserveOnSafe(AsyncContext.From(scheduler), forceYielding: true);
}
