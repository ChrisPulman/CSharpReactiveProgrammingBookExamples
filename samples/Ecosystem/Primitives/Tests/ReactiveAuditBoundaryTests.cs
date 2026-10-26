using Ecosystem.Primitives;
using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;
using Microsoft.Reactive.Testing;

public sealed class ReactiveAuditBoundaryTests
{
    [Test]
    public async Task Schedule_PreservesOrderAndStopsAfterCancellation()
    {
        var scheduler = new TestScheduler();
        var values = new List<int>();
        await using var source = Signal.Create<int>();
        using var emissionCancellation = new CancellationTokenSource();
        await using var subscription = await ReactiveAuditBoundary.Schedule(source, scheduler)
            .SubscribeAsync((value, _) =>
            {
                values.Add(value);
                return ValueTask.CompletedTask;
            }, CancellationToken.None);

        var first = source.OnNextAsync(1, CancellationToken.None).AsTask();
        scheduler.AdvanceBy(1);
        await first;
        var second = source.OnNextAsync(2, CancellationToken.None).AsTask();
        scheduler.AdvanceBy(1);
        await second;
        var pending = source.OnNextAsync(3, emissionCancellation.Token).AsTask();
        emissionCancellation.Cancel();
        scheduler.AdvanceBy(1);
        await pending;

        await Assert.That(values.SequenceEqual(new[] { 1, 2 })).IsTrue();
    }
}




