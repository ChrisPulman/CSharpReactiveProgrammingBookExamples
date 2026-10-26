using FactoryScope.Application.Services;
using FactoryScope.Application.ViewModels;
using FactoryScope.Domain.Models;
using ReactiveUI.Builder;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Primitives.Signals;


namespace FactoryScope.Application.Tests;

public sealed class DashboardViewModelTests
{
    static DashboardViewModelTests()
    {
        RxAppBuilder.CreateReactiveUIBuilder()
            .WithCoreServices()
            .BuildApp();
    }

    /// <summary>Verifies online counts exclude stale and offline devices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnlineDeviceCount_Should_Reflect_Online_NonStale_Devices()
    {
        var source = new StubTelemetrySource(
            Signal.Emit(new DeviceHealth("dev-1", true, false, DateTimeOffset.UtcNow, "Online"))
                .Concat(Signal.Emit(new DeviceHealth("dev-2", true, true, DateTimeOffset.UtcNow, "Stale")))
                .Concat(Signal.Emit(new DeviceHealth("dev-3", false, false, DateTimeOffset.UtcNow, "Offline"))),
            Signal.None<AlarmRecord>());

        using var vm = new DashboardViewModel(source, new StubCommandPublisher());

        await Assert.That(vm.OnlineDeviceCount).IsEqualTo(1);
        await Assert.That(vm.StaleDeviceCount).IsEqualTo(1);
    }

    /// <summary>Verifies text filtering updates the bound device collection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterText_Should_Filter_DeviceRows()
    {
        var source = new StubTelemetrySource(
            Signal.Emit(new DeviceHealth("pump-1", true, false, DateTimeOffset.UtcNow, "Online"))
                .Concat(Signal.Emit(new DeviceHealth("valve-1", true, false, DateTimeOffset.UtcNow, "Online"))),
            Signal.None<AlarmRecord>());

        using var vm = new DashboardViewModel(source, new StubCommandPublisher());
        vm.FilterText = "pump";

        await Assert.That(vm.DeviceRows.Count).IsEqualTo(1);
        await Assert.That(vm.DeviceRows[0].DeviceId).IsEqualTo("pump-1");
    }

    /// <summary>Verifies active alarm projections exclude cleared records.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActiveAlarmCount_Should_Reflect_Active_Alarm_Projection()
    {
        var source = new StubTelemetrySource(
            Signal.None<DeviceHealth>(),
            Signal.Emit(new AlarmRecord("a-1", "dev-1", "Warning", "Low pressure", true, DateTimeOffset.UtcNow))
                .Concat(Signal.Emit(new AlarmRecord("a-2", "dev-2", "Critical", "High temperature", true, DateTimeOffset.UtcNow)))
                .Concat(Signal.Emit(new AlarmRecord("a-3", "dev-3", "Info", "Cleared", false, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow))));

        using var vm = new DashboardViewModel(source, new StubCommandPublisher());

        await Assert.That(vm.ActiveAlarmCount).IsEqualTo(2);
        await Assert.That(vm.ActiveAlarms.Count).IsEqualTo(2);
    }

    /// <summary>Verifies restart commands publish the requested device identifier.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RestartDevice_Command_Should_Invoke_Publisher()
    {
        var publisher = new StubCommandPublisher();
        var source = new StubTelemetrySource(Signal.None<DeviceHealth>(), Signal.None<AlarmRecord>());
        using var vm = new DashboardViewModel(source, publisher);

        await vm.RestartDevice.Execute("dev-42");

        await Assert.That(publisher.LastDeviceId).IsEqualTo("dev-42");
        await Assert.That(publisher.RestartCallCount).IsEqualTo(1);
    }

    /// <summary>Verifies acknowledgements remove alarms from the active projection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeAlarm_Command_Should_Clear_Alarm_From_Active_View()
    {
        var publisher = new StubCommandPublisher();
        var source = new StubTelemetrySource(
            Signal.None<DeviceHealth>(),
            Signal.Emit(new AlarmRecord("a-1", "dev-1", "Warning", "Low pressure", true, DateTimeOffset.UtcNow)));

        using var vm = new DashboardViewModel(source, publisher);
        await Assert.That(vm.ActiveAlarmCount).IsEqualTo(1);

        await vm.AcknowledgeAlarm.Execute("a-1");

        await Assert.That(publisher.AcknowledgeCallCount).IsEqualTo(1);
        await Assert.That(publisher.LastAlarmId).IsEqualTo("a-1");
        await Assert.That(vm.ActiveAlarmCount).IsEqualTo(0);
        await Assert.That(vm.ActiveAlarms.Count).IsEqualTo(0);
    }

    /// <summary>Verifies UI projections wait until their sequencer advances.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeviceProjection_Should_Wait_For_UiSequencer()
    {
        var scheduler = new VirtualClock();
        using var health = new Signal<DeviceHealth>();
        using var vm = new DashboardViewModel(
            new StubTelemetrySource(health, Signal.None<AlarmRecord>()),
            new StubCommandPublisher(), scheduler);

        health.OnNext(new DeviceHealth("pump-1", true, false, DateTimeOffset.UtcNow, "Online"));
        await Assert.That(vm.DeviceRows.Count).IsEqualTo(0);
        scheduler.AdvanceBy(TimeSpan.FromTicks(1));
        await Assert.That(vm.DeviceRows.Count).IsEqualTo(1);
        await Assert.That(vm.OnlineDeviceCount).IsEqualTo(1);
    }

    private sealed class StubTelemetrySource : IDeviceTelemetrySource
    {
        private readonly IObservable<DeviceHealth> health;
        private readonly IObservable<AlarmRecord> alarms;

        public StubTelemetrySource(IObservable<DeviceHealth> health, IObservable<AlarmRecord> alarms)
        {
            this.health = health;
            this.alarms = alarms;
        }

        public IObservable<DeviceTelemetry> ObserveTelemetry() => Signal.None<DeviceTelemetry>();
        public IObservable<DeviceHealth> ObserveHealth() => health;
        public IObservable<AlarmRecord> ObserveAlarms() => alarms;
    }

    private sealed class StubCommandPublisher : ICommandPublisher
    {
        public int RestartCallCount { get; private set; }
        public int AcknowledgeCallCount { get; private set; }
        public string? LastDeviceId { get; private set; }
        public string? LastAlarmId { get; private set; }

        public Task PublishRestartAsync(string deviceId, CancellationToken cancellationToken = default)
        {
            RestartCallCount++;
            LastDeviceId = deviceId;
            return Task.CompletedTask;
        }

        public Task AcknowledgeAlarmAsync(string alarmId, CancellationToken cancellationToken = default)
        {
            AcknowledgeCallCount++;
            LastAlarmId = alarmId;
            return Task.CompletedTask;
        }
    }
}

