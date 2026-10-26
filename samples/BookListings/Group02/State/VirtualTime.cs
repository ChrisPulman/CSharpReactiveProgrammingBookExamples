using Microsoft.Reactive.Testing;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.Group02.State;

public static class VirtualTime
{
    public static ITestableObserver<string> ThrottleExample()
    {
        var scheduler = new TestScheduler();
        var input = scheduler.CreateHotObservable(
            ReactiveTest.OnNext(100, "a"),
            ReactiveTest.OnNext(150, "ab"),
            ReactiveTest.OnNext(500, "abc"),
            ReactiveTest.OnCompleted<string>(1000));

        // Subscribe before the first input: Start's default subscription time is 200.
        return scheduler.Start(
            () => input.Throttle(TimeSpan.FromTicks(200), scheduler),
            created: 0, subscribed: 1, disposed: 1100);
    }

    public static IObservable<bool> ObserveFreshness(
        IObservable<DateTimeOffset> heartbeats,
        TimeSpan timeout,
        IScheduler scheduler) =>
        heartbeats.Select(_ =>
                Observable.Return(true)
                    .Concat(Observable.Timer(timeout, scheduler).Select(_ => false)))
            .Switch()
            .StartWith(false)
            .DistinctUntilChanged();
}
