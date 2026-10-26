using Ecosystem.Primitives;
using ReactiveUI.Primitives.Async;
using System.Reactive.Linq;

public sealed class LessonsTests
{
    [Test]
    public async Task CoreOnly_ProducesReadingAndCompletion()
    {
        var values = new List<int>();
        bool completed = false;
        using var subscription = CoreContract.Reading(42).Subscribe(values.Add, () => completed = true);
        await Assert.That(values).IsEquivalentTo(new[] { 42 });
        await Assert.That(completed).IsTrue();
    }

    [Test]
    public async Task Session_RejectsInvalidReadingsAndStopsOnDispose()
    {
        var values = new List<double>();
        var session = new TelemetrySession();
        using var subscription = session.Latest.Changed.Subscribe(values.Add);
        session.Publish(double.NaN);
        session.Publish(23.456);
        await Assert.That(session.Latest.Value).IsEqualTo(23.46);
        session.Dispose();
        await Assert.That(values).IsEquivalentTo(new[] { 0d, 23.46 });
    }

    [Test]
    public async Task Audit_PreservesOrderAndObservesCancellation()
    {
        await Assert.That(await OrderedAudit.RunAsync(CancellationToken.None)).IsEquivalentTo(new[] { 1, 2 });
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        await Assert.That(async () => { await OrderedAudit.RunAsync(cancelled.Token); }).Throws<OperationCanceledException>();
    }

    [Test]
    public async Task EventGenerator_DetachesWhenSubscriptionIsDisposed()
    {
        var device = new DeviceEvents();
        int count = 0;
        var subscription = GeneratedEvents.Observe(device, _ => count++);
        device.Publish();
        subscription.Dispose();
        device.Publish();
        await Assert.That(count).IsEqualTo(1);
    }

    [Test]
    public async Task Disposable_ReleasesOnlyOnce()
    {
        int count = 0;
        var owner = OwnedCallback.Create(() => count++);
        owner.Dispose(); owner.Dispose();
        await Assert.That(count).IsEqualTo(1);
    }

    [Test]
    public async Task ReactiveVariant_UsesInjectedSchedulerAndCurrentHelpers()
    {
        var scheduler = new Microsoft.Reactive.Testing.TestScheduler();
        var values = new List<int>();
        using var subscription = Compatibility.Freshness(scheduler).Subscribe(stale =>
        {
            if (!stale.IsStale) values.Add(stale.Update);
        });
        await Assert.That(values).IsEquivalentTo(new[] { 10, 11 });
    }

    [Test]
    public async Task AsyncCoreOnly_SignalCanBeObservedDirectly()
    {
        await using var source = AsyncContract.Create();
        int received = 0;
        await using var subscription = await source.SubscribeAsync((value, _) =>
        { received = value; return ValueTask.CompletedTask; });
        await source.OnNextAsync(7, CancellationToken.None);
        await Assert.That(received).IsEqualTo(7);
    }
}
