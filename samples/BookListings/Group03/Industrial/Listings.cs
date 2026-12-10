using ReactiveList.Reactive.Collections;
using IoT.Driver.Core;
using IoT.Driver.S7PlcRx.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Industrial;

public sealed record Sample(string DeviceId, string Point, double Value, DateTimeOffset Timestamp);
public sealed record AlarmState(string AlarmId, string DeviceId, string Severity, bool Active, DateTimeOffset ChangedAt);
public sealed record CommandAck(string CommandId, string State, string Detail);

public static class Listings
{
    public static SimulatorLogicalTagClient CreateTemperatureSimulator()
    {
        var tag = new LogicalTag("Pump1Temperature", "DB1.DBD0", "Single",
            new LogicalTagOptions { AccessMode = LogicalTagAccessMode.ReadWrite });
        var address = new TagTransportAddress("S7", "DB1", "Single", TagTransferAccess.Read, "", 0, 4);
        var binding = SimulatorTagBinding.Create<float>(tag, address,
            static bytes => BitConverter.ToSingle(bytes.ToArray()), static value => BitConverter.GetBytes(value));
        return new SimulatorLogicalTagClient([binding], new SimulatorMemoryImage(),
            new TagTransferPlanner(new TagTransferCapabilities(64)));
    }

    public static IObservable<AlarmState> AlarmEvents(ILogicalTagClient plc) =>
        AlarmEvents(plc.Observe("Pump1Temperature").Select(static value => (float?)value.Value));

    public static QuaternaryList<Sample> RetainRecent(IEnumerable<Sample> batch, DateTimeOffset now)
    {
        var samples = new QuaternaryList<Sample>();
        samples.AddIndex("ByDevice", static sample => sample.DeviceId);
        samples.AddIndex("ByPoint", static sample => sample.Point);
        samples.AddRange(batch);
        samples.RemoveMany(sample => sample.Timestamp < now.AddHours(-1));
        return samples;
    }

    public static IObservable<AlarmState> AlarmEvents(IObservable<float?> temperatures) => temperatures
        .Where(static value => value.HasValue)
        .Select(static value => new AlarmState("pump-1-high-temperature", "pump-1", "High",
            value!.Value > 80f, DateTimeOffset.UtcNow))
        .DistinctUntilChanged(static alarm => (alarm.AlarmId, alarm.Active, alarm.Severity));

    public static QuaternaryDictionary<string, AlarmState> CreateAlarmCache()
    {
        var alarms = new QuaternaryDictionary<string, AlarmState>();
        alarms.AddValueIndex("BySeverity", static alarm => alarm.Severity);
        alarms.AddValueIndex("ByDevice", static alarm => alarm.DeviceId);
        return alarms;
    }

    // The adapter compiles against the actual production PLC contract. Hardware is
    // deliberately injected at this boundary; tests drive the same stream logic.
    public static IObservable<AlarmState> AlarmEvents(IRxS7 plc) => AlarmEvents(plc.Observe(new IoT.Driver.Core.LogicalTagKey<float>("Pump1Temperature")).Select(static value => (float?)value));

    public static IObservable<CommandAck> ExecuteStartCommand(IRxS7 plc, string commandId, bool requestedState) =>
        ExecuteStartCommand(plc.Observe(new IoT.Driver.Core.LogicalTagKey<bool>("Pump1StartAck")).Select(static value => (bool?)value), state => plc.Value("Pump1StartRequest", state),
            commandId, requestedState, Scheduler.Default);

    public static IObservable<CommandAck> ExecuteStartCommand(IObservable<bool?> acknowledgements,
        Action<bool> write, string commandId, bool requestedState, IScheduler scheduler) =>
        Observable.Create<CommandAck>(observer =>
        {
            // Subscribe before the write so even a synchronous acknowledgement is observed.
            var subscription = acknowledgements
                .Where(value => value.HasValue && value.Value == requestedState)
                .Take(1)
                .Select(_ => new CommandAck(commandId, "Completed", "PLC acknowledgement observed"))
                .Timeout(TimeSpan.FromSeconds(5), scheduler)
                .Catch<CommandAck, TimeoutException>(_ => Observable.Return(
                    new CommandAck(commandId, "TimedOut", "No acknowledgement within 5 seconds")))
                .Subscribe(observer);
            write(requestedState);
            return subscription;
        });
}

public sealed class SimulatedPlc : IDisposable
{
    public Subject<bool?> Acknowledgements { get; } = new();
    public bool? LastRequest { get; private set; }
    public void WriteStart(bool state)
    {
        LastRequest = state;
        Acknowledgements.OnNext(state);
    }
    public void Dispose()
    {
        Acknowledgements.Dispose();
    }
}


