using FactoryScope.Application.Services;
using FactoryScope.Domain.Interfaces;
using FactoryScope.Domain.Models;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Primitives.Signals;

namespace FactoryScope.Infrastructure.Simulation;

public sealed class SimulatedTelemetrySource : IDeviceTelemetrySource
{
    private readonly ISystemClock clock;
    private readonly ISequencer sequencer;

    public SimulatedTelemetrySource(ISystemClock clock, ISequencer? sequencer = null)
    {
        this.clock = clock;
        this.sequencer = sequencer ?? ThreadPoolSequencer.Instance;
    }

    public IObservable<DeviceTelemetry> ObserveTelemetry() =>
        Signal.Every(TimeSpan.FromSeconds(1), sequencer)
            .Map(index => new DeviceTelemetry(
                DeviceId: $"sim-{(index % 3) + 1}",
                MetricName: "Temperature",
                Value: 20 + Random.Shared.NextDouble() * 10,
                Timestamp: clock.UtcNow));

    public IObservable<DeviceHealth> ObserveHealth() =>
        Signal.Every(TimeSpan.FromSeconds(1), sequencer)
            .Map(index =>
            {
                var deviceId = $"sim-{(index % 3) + 1}";
                var isStale = index % 5 == 4;
                var isOnline = index % 7 != 6;
                var status = !isOnline ? "Offline" : isStale ? "Stale" : "Online";

                return new DeviceHealth(
                    DeviceId: deviceId,
                    IsOnline: isOnline,
                    IsStale: isStale,
                    LastUpdated: clock.UtcNow,
                    StatusText: status);
            });

    public IObservable<AlarmRecord> ObserveAlarms() =>
        Signal.Every(TimeSpan.FromSeconds(5), sequencer)
            .Map(index =>
            {
                var active = index % 3 != 2;
                return new AlarmRecord(
                    AlarmId: $"alarm-{index % 4}",
                    DeviceId: $"sim-{(index % 3) + 1}",
                    Severity: index % 2 == 0 ? "Warning" : "Critical",
                    Message: active ? "Simulated alarm active" : "Simulated alarm cleared",
                    IsActive: active,
                    RaisedAt: clock.UtcNow,
                    ClearedAt: active ? null : clock.UtcNow);
            });
}
