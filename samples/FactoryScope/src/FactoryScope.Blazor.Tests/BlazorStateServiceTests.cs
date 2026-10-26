using ReactiveUI.Primitives.Async;

namespace FactoryScope.Blazor.Tests;

public sealed class BlazorStateServiceTests
{
    /// <summary>Search publishes the initial state, loading state, and populated result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchStateService_Should_Publish_Loading_And_Completed_States()
    {
        await using var service = new SearchStateService();
        var states = new List<SearchState>();
        await using var subscription = await service.States.SubscribeAsync(states.Add);

        await service.SearchAsync("reactive");

        await Assert.That(states.Count).IsEqualTo(3);
        await Assert.That(states[0]).IsEqualTo(SearchState.Empty);
        await Assert.That(states[1].IsLoading).IsTrue();
        await Assert.That(states[1].Query).IsEqualTo("reactive");
        await Assert.That(states[1].Status).IsEqualTo("Searching...");
        await Assert.That(states[^1].IsLoading).IsFalse();
        await Assert.That(states[^1].Status).IsEqualTo("Complete");
        await Assert.That(states[^1].Results).IsEquivalentTo(new[]
        {
            "reactive result 1", "reactive result 2", "reactive result 3"
        });
    }

    /// <summary>A late subscriber receives the most recent completed search.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchStateService_Should_Replay_Current_State()
    {
        await using var service = new SearchStateService();
        await service.SearchAsync("late");
        var states = new List<SearchState>();
        await using var subscription = await service.States.SubscribeAsync(states.Add);

        await Assert.That(states.Count).IsEqualTo(1);
        await Assert.That(states[0].Query).IsEqualTo("late");
        await Assert.That(states[0].Status).IsEqualTo("Complete");
    }

    /// <summary>Manual events are delivered without replaying old events to new subscribers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeviceEventStreamService_Should_Publish_Manual_Event()
    {
        await using var service = new DeviceEventStreamService();
        var events = new List<DeviceEvent>();
        await using var subscription = await service.Events.SubscribeAsync(events.Add);
        var evt = new DeviceEvent("dev-1", "Manual event", "Info", DateTimeOffset.UtcNow);

        await service.PublishEventAsync(evt);
        var lateEvents = new List<DeviceEvent>();
        await using var lateSubscription = await service.Events.SubscribeAsync(lateEvents.Add);

        await Assert.That(events).IsEquivalentTo(new[] { evt });
        await Assert.That(lateEvents.Count).IsEqualTo(0);
    }

    /// <summary>Disposing a subscription stops subsequent event delivery.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeviceEventStreamService_Disposed_Subscription_Should_Stop_Notifications()
    {
        await using var service = new DeviceEventStreamService();
        var events = new List<DeviceEvent>();
        var subscription = await service.Events.SubscribeAsync(events.Add);
        await subscription.DisposeAsync();

        await service.PublishEventAsync(new DeviceEvent("dev-1", "Ignored", "Info", DateTimeOffset.UtcNow));

        await Assert.That(events.Count).IsEqualTo(0);
    }

    /// <summary>Starting an active simulation twice does not publish a second initial event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeviceEventStreamService_StartSimulation_Should_Be_Idempotent()
    {
        await using var service = new DeviceEventStreamService();
        var firstEvent = new TaskCompletionSource<DeviceEvent>(TaskCreationOptions.RunContinuationsAsynchronously);
        var count = 0;
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var subscription = await service.Events.SubscribeAsync(async (evt, token) =>
        {
            Interlocked.Increment(ref count);
            firstEvent.TrySetResult(evt);
            await release.Task.WaitAsync(token);
        });

        try
        {
            service.StartSimulation();
            service.StartSimulation();
            var evt = await firstEvent.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await Assert.That(count).IsEqualTo(1);
            await Assert.That(evt.Message).IsEqualTo("Heartbeat 1");
            await Assert.That(evt.Severity).IsEqualTo("Info");
        }
        finally
        {
            release.TrySetResult();
        }
    }
}
