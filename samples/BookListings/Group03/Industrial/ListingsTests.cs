using Microsoft.Reactive.Testing;
using IoT.Driver.Core;
using IoT.Driver.S7PlcRx.Reactive;
using IoT.Driver.S7PlcRx.Mock;
using System.Buffers.Binary;
using MQTTnet;
using MQTTnet.Server;
using MQTTnet.Rx.Client;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using System.Reactive.Subjects;
using System.Text.Json;

namespace Industrial;

public sealed class ListingsTests
{
    [Test]
    [NotInParallel("s7-loopback-port-102")]
    public async Task Listing54_ActualS7DriverObservesManagedSimulator(CancellationToken cancellationToken)
    {
        using var server = new ManagedS7Server();
        server.Memory.Register(S7MemoryArea.DataBlock, 1, 16);
        var bytes = new byte[4];
        BinaryPrimitives.WriteSingleBigEndian(bytes, 90f);
        server.Memory.Write(S7MemoryArea.DataBlock, 1, 0, bytes);
        server.Start("127.0.0.2");
        using IRxS7 plc = S71500.Create("127.0.0.2", 0, 1, null, 25);
        TagOperations.AddUpdateTagItem(plc, typeof(float), "Pump1Temperature", "DB1.DBD0");
        var alarm = await Listings.AlarmEvents(plc).FirstAsync(static alarm => alarm.Active)
            .ToTask(cancellationToken).WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
        await Assert.That(alarm.DeviceId).IsEqualTo("pump-1");
        var cleared = Listings.AlarmEvents(plc).FirstAsync(static alarm => !alarm.Active).ToTask(cancellationToken);
        BinaryPrimitives.WriteSingleBigEndian(bytes, 70f);
        server.Memory.Write(S7MemoryArea.DataBlock, 1, 0, bytes);
        await Assert.That((await cleared.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken)).Active).IsFalse();
    }

    [Test]
    [NotInParallel("s7-loopback-port-102")]
    public async Task Listing55_ActualS7DriverWritesAndObservesAcknowledgement(CancellationToken cancellationToken)
    {
        using var server = new ManagedS7Server();
        server.Memory.Register(S7MemoryArea.DataBlock, 1, 16);
        server.Memory.Changed += (_, change) =>
        {
            if (change.Offset == 4)
                server.Memory.Write(S7MemoryArea.DataBlock, 1, 5, change.Data);
        };
        server.Start("127.0.0.2");
        using IRxS7 plc = S71500.Create("127.0.0.2", 0, 1, null, 25);
        TagOperations.AddUpdateTagItem(plc, typeof(bool), "Pump1StartRequest", "DB1.DBX4.0");
        TagOperations.AddUpdateTagItem(plc, typeof(bool), "Pump1StartAck", "DB1.DBX5.0");
        await plc.IsConnected.FirstAsync(static connected => connected).ToTask(cancellationToken)
            .WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
        var result = await Listings.ExecuteStartCommand(plc, "start-wire-1", true)
            .FirstAsync().ToTask(cancellationToken).WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
        await Assert.That(result.State).IsEqualTo("Completed");
    }

    [Test]
    public async Task Listing53_RetainsRecentSamples()
    {
        var now = DateTimeOffset.UtcNow;
        var samples = Listings.RetainRecent([
            new Sample("pump-1", "temperature", 72, now),
            new Sample("pump-2", "temperature", 66, now.AddHours(-2))], now);
        await Assert.That(samples.Count).IsEqualTo(1);
    }

    [Test]
    public async Task Listing54_CachesAlarmTransitions()
    {
        var plc = Listings.CreateTemperatureSimulator();
        var alarms = Listings.CreateAlarmCache();
        var transitions = new List<bool>();
        using var subscription = Listings.AlarmEvents(plc).Subscribe(alarm =>
        {
            alarms.AddOrUpdate(alarm.AlarmId, alarm);
            transitions.Add(alarm.Active);
        });
        var key = new LogicalTagKey<float>("Pump1Temperature");
        foreach (var temperature in new[] { 75f, 90f, 92f, 70f })
        {
            var written = await plc.WriteAsync(key, temperature);
            await Assert.That(written.Succeeded).IsTrue();
        }
        await Assert.That(transitions.SequenceEqual([false, true, false])).IsTrue();
        await Assert.That(alarms["pump-1-high-temperature"].Active).IsFalse();
    }

    [Test]
    public async Task Listing54_IgnoresMissingTemperature()
    {
        var alarms = new List<AlarmState>();
        using var subscription = Listings.AlarmEvents(Observable.Return<float?>(null)).Subscribe(alarms.Add);
        await Assert.That(alarms.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Listing55_ObservesSynchronousAcknowledgement()
    {
        using var plc = new SimulatedPlc();
        var scheduler = new TestScheduler();
        var result = await Listings.ExecuteStartCommand(plc.Acknowledgements, plc.WriteStart,
            "start-1", true, scheduler).FirstAsync();
        await Assert.That(result.State).IsEqualTo("Completed");
        await Assert.That(plc.LastRequest == true).IsTrue();
    }

    [Test]
    public async Task Listing55_IgnoresMissingAndNonmatchingAcknowledgements()
    {
        using var acknowledgements = new Subject<bool?>();
        var scheduler = new TestScheduler();
        var results = new List<CommandAck>();
        using var subscription = Listings.ExecuteStartCommand(acknowledgements, _ => { },
            "start-3", true, scheduler).Subscribe(results.Add);
        acknowledgements.OnNext(null);
        acknowledgements.OnNext(false);
        await Assert.That(results.Count).IsEqualTo(0);
        acknowledgements.OnNext(true);
        await Assert.That(results.Single().State).IsEqualTo("Completed");
    }

    [Test]
    public async Task Listing55_TimesOutUnacknowledgedCommand()
    {
        var scheduler = new TestScheduler();
        CommandAck? result = null;
        using var subscription = Listings.ExecuteStartCommand(Observable.Never<bool?>(), _ => { },
            "start-2", true, scheduler).Subscribe(ack => result = ack);
        scheduler.AdvanceBy(TimeSpan.FromSeconds(5).Ticks);
        await Assert.That(result!.State).IsEqualTo("TimedOut");
    }

    [Test]
    public async Task Listing56_PublishesAlarmToLocalBroker(CancellationToken cancellationToken)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        var options = new MqttServerOptionsBuilder().WithDefaultEndpoint().WithDefaultEndpointPort(port).Build();
        using var broker = new MqttServerFactory().CreateMqttServer(options);
        var received = new TaskCompletionSource<MqttApplicationMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        broker.InterceptingPublishAsync += args =>
        {
            received.TrySetResult(args.ApplicationMessage);
            return Task.CompletedTask;
        };
        await broker.StartAsync();
        var gateway = Create.ResilientMqttClient()
            .WithResilientClientOptions(options => options
                .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
                .WithClientOptions(client => client.WithTcpServer("127.0.0.1", port)
                    .WithClientId("edge-gateway-1")));
        using var alarmEvents = new Subject<AlarmState>();
        var published = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var publisher = gateway
            .PublishMessage(alarmEvents.Select(static alarm => (
                topic: $"site/demo/area/fill/device/{alarm.DeviceId}/alarm/{alarm.AlarmId}",
                payLoad: JsonSerializer.Serialize(alarm))))
            .Subscribe(_ => published.TrySetResult(), error => published.TrySetException(error));
        var alarm = new AlarmState("high-temp", "pump-1", "High", true, DateTimeOffset.UtcNow);
        alarmEvents.OnNext(alarm);
        await published.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
        var packet = await received.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
        await Assert.That(packet.Topic).IsEqualTo("site/demo/area/fill/device/pump-1/alarm/high-temp");
        await Assert.That(JsonSerializer.Deserialize<AlarmState>(packet.ConvertPayloadToString())).IsEqualTo(alarm);
        await broker.StopAsync();
    }
}




