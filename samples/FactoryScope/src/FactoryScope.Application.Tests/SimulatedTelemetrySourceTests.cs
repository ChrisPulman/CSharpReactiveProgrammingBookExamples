using FactoryScope.Domain.Interfaces;
using FactoryScope.Domain.Models;
using FactoryScope.Infrastructure.Simulation;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;

namespace FactoryScope.Application.Tests;

public sealed class SimulatedTelemetrySourceTests
{
    /// <summary>Verifies periodic device identity, health transitions, and timestamps against virtual time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObserveHealth_VirtualTime_PreservesDeviceAndStatusRotation()
    {
        var clock = new VirtualClock();
        var source = new SimulatedTelemetrySource(new SequencerClock(clock), clock);
        var health = new List<DeviceHealth>();
        using var subscription = source.ObserveHealth().SubscribePrimitives(health.Add);

        clock.AdvanceBy(TimeSpan.FromMilliseconds(999));
        await Assert.That(health.Count).IsEqualTo(0);
        clock.AdvanceBy(TimeSpan.FromMilliseconds(6001));

        await Assert.That(health.Select(x => x.DeviceId).SequenceEqual(new[] { "sim-1", "sim-2", "sim-3", "sim-1", "sim-2", "sim-3", "sim-1" })).IsTrue();
        await Assert.That(health.Count).IsEqualTo(7);
        await Assert.That(health[0].StatusText).IsEqualTo("Online");
        await Assert.That(health[4].IsStale).IsTrue();
        await Assert.That(health[4].StatusText).IsEqualTo("Stale");
        await Assert.That(health[6].IsOnline).IsFalse();
        await Assert.That(health[6].StatusText).IsEqualTo("Offline");
        await Assert.That(health[0].LastUpdated).IsEqualTo(clock.Now - TimeSpan.FromSeconds(6));
        await Assert.That(health[6].LastUpdated).IsEqualTo(clock.Now);
    }

    /// <summary>Verifies active and cleared alarms retain their five-second cadence and timestamps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObserveAlarms_VirtualTime_PreservesActiveAndClearedCycle()
    {
        var clock = new VirtualClock();
        var source = new SimulatedTelemetrySource(new SequencerClock(clock), clock);
        var alarms = new List<AlarmRecord>();
        using var subscription = source.ObserveAlarms().SubscribePrimitives(alarms.Add);

        clock.AdvanceBy(TimeSpan.FromSeconds(15));

        await Assert.That(alarms.Count).IsEqualTo(3);
        await Assert.That(alarms[0].AlarmId).IsEqualTo("alarm-0");
        await Assert.That(alarms[0].DeviceId).IsEqualTo("sim-1");
        await Assert.That(alarms[0].Severity).IsEqualTo("Warning");
        await Assert.That(alarms[0].IsActive).IsTrue();
        await Assert.That(alarms[0].ClearedAt).IsNull();
        await Assert.That(alarms[1].Severity).IsEqualTo("Critical");
        await Assert.That(alarms[1].IsActive).IsTrue();
        await Assert.That(alarms[2].IsActive).IsFalse();
        await Assert.That(alarms[2].Message).IsEqualTo("Simulated alarm cleared");
        await Assert.That(alarms[2].ClearedAt).IsEqualTo(clock.Now);
        await Assert.That(alarms[0].RaisedAt).IsEqualTo(clock.Now - TimeSpan.FromSeconds(10));
        await Assert.That(alarms[2].RaisedAt).IsEqualTo(clock.Now);
    }

    /// <summary>Verifies telemetry starts at the first interval and disposing its subscription cancels future values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObserveTelemetry_DisposedSubscription_StopsFutureTicks()
    {
        var clock = new VirtualClock();
        var source = new SimulatedTelemetrySource(new SequencerClock(clock), clock);
        var telemetry = new List<DeviceTelemetry>();
        using var subscription = source.ObserveTelemetry().SubscribePrimitives(telemetry.Add);
        clock.AdvanceBy(TimeSpan.FromSeconds(1));

        await Assert.That(telemetry.Count).IsEqualTo(1);
        await Assert.That(telemetry[0].DeviceId).IsEqualTo("sim-1");
        await Assert.That(telemetry[0].MetricName).IsEqualTo("Temperature");
        await Assert.That(telemetry[0].Timestamp).IsEqualTo(clock.Now);
        await Assert.That(telemetry[0].Value).IsGreaterThanOrEqualTo(20).And.IsLessThan(30);

        subscription.Dispose();
        clock.AdvanceBy(TimeSpan.FromSeconds(30));
        await Assert.That(telemetry.Count).IsEqualTo(1);
    }

    private sealed class SequencerClock(VirtualClock clock) : ISystemClock
    {
        public DateTimeOffset UtcNow => clock.Now;
    }
}

