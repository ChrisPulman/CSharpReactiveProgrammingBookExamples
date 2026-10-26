using Microsoft.Reactive.Testing;
using System.Reactive;
using System.Reactive.Linq;
using TUnit.Core;
using TUnit.Assertions;

namespace BookListings.Streams;

public sealed class FreshnessTests
{
    [Test]
    public async Task FreshnessTurnsFalseAfterSilence()
    {
        var scheduler = new TestScheduler();
        var heartbeats = scheduler.CreateHotObservable(
            ReactiveTest.OnNext(100, Unit.Default),
            ReactiveTest.OnNext(200, Unit.Default));
        var observer = scheduler.CreateObserver<bool>();
        using var subscription = Freshness.Observe(
            heartbeats, scheduler, TimeSpan.FromTicks(50)).Subscribe(observer);
        scheduler.AdvanceTo(260);
        var actual = observer.Messages
            .Select(message => (message.Time, message.Value.Value));
        await Assert.That(actual.SequenceEqual(new[]
        {
            (0L, false), (100L, true), (150L, false),
            (200L, true), (250L, false)
        })).IsTrue();
    }
}
