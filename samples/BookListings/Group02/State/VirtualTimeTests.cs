using Microsoft.Reactive.Testing;
using System.Reactive;
using System.Reactive.Linq;

namespace BookListings.Group02.State;

public class VirtualTimeTests
{
    [Test]
    public async Task Throttle_QuietWindow_EmitsLastInputAtExactTimes()
    {
        var results = VirtualTime.ThrottleExample();
        var messages = results.Messages.Where(m => m.Value.Kind == NotificationKind.OnNext).ToArray();
        await Assert.That(messages.Length).IsEqualTo(2);
        await Assert.That(messages[0].Time).IsEqualTo(350);
        await Assert.That(messages[0].Value.Value).IsEqualTo("ab");
        await Assert.That(messages[1].Time).IsEqualTo(700);
        await Assert.That(messages[1].Value.Value).IsEqualTo("abc");
        await Assert.That(results.Messages.Last().Value.Kind).IsEqualTo(NotificationKind.OnCompleted);
        Console.WriteLine("listing35: ab@350, abc@700, completed@1000");
    }

    [Test]
    public async Task Freshness_NewerHeartbeat_CancelsOldExpiry()
    {
        var scheduler = new TestScheduler();
        var heartbeats = scheduler.CreateHotObservable(
            ReactiveTest.OnNext(10, DateTimeOffset.UnixEpoch),
            ReactiveTest.OnNext(40, DateTimeOffset.UnixEpoch.AddSeconds(1)));
        var observer = scheduler.CreateObserver<bool>();
        using var subscription = VirtualTime.ObserveFreshness(
            heartbeats, TimeSpan.FromTicks(50), scheduler).Subscribe(observer);
        scheduler.AdvanceTo(100);
        await Assert.That(observer.Messages.Count).IsEqualTo(3);
        await Assert.That(observer.Messages[0].Value.Value).IsFalse();
        await Assert.That(observer.Messages[1].Time).IsEqualTo(10);
        await Assert.That(observer.Messages[1].Value.Value).IsTrue();
        await Assert.That(observer.Messages[2].Time).IsEqualTo(90);
        await Assert.That(observer.Messages[2].Value.Value).IsFalse();
        Console.WriteLine("listing37: false@0, true@10, false@90; old expiry@60 cancelled");
    }
}
