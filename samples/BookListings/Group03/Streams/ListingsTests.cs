using ReactiveList.Reactive.Collections;
using IoT.Driver.Core;
using IoT.Driver.S7PlcRx.Mock;
using IoT.Driver.S7PlcRx.Reactive;
using IoT.Driver.S7PlcRx.Reactive.Enums;
using Microsoft.Reactive.Testing;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
using System.Buffers;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Reactive.Threading.Tasks;
using System.Text.Json;
using TUnit.Assertions;
using TUnit.Core;

namespace BookListings.Streams;

public sealed class ListingsTests
{
    [Test]
    public async Task Listing66_RealS7DriverPublishesSimulatorTemperature(CancellationToken cancellationToken)
    {
        using var simulator = new ManagedS7Server();
        byte[] memory = simulator.Memory.Register(S7MemoryArea.DataBlock, 1, 32);
        BinaryPrimitives.WriteSingleBigEndian(memory, 42);
        // A separate loopback address avoids sharing the standard S7 port with other sample groups.
        simulator.Start("127.0.0.3", 102);
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        using var broker = new MqttServerFactory().CreateMqttServer(new MqttServerOptionsBuilder()
            .WithDefaultEndpoint().WithDefaultEndpointPort(port).Build());
        var received = new TaskCompletionSource<MqttApplicationMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        broker.InterceptingPublishAsync += args =>
        {
            received.TrySetResult(args.ApplicationMessage);
            return Task.CompletedTask;
        };
        await broker.StartAsync();
        using var client = new MqttClientFactory().CreateMqttClient();
        await client.ConnectAsync(new MqttClientOptionsBuilder().WithTcpServer("127.0.0.1", port)
            .WithClientId("real-s7-publisher").Build(), cancellationToken);
        using var plc = new RxS7(new RxS7Options(new S7ConnectionOptions(CpuType.S71500, "127.0.0.3", 0, 1)));
        var scheduler = new TestScheduler();
        using var publisher = new S7TemperaturePublisher(plc, Observable.Return(client), scheduler,
            exception => received.TrySetException(exception));
        float value = await plc.Observe(new LogicalTagKey<float>("Line1Temperature")).FirstAsync()
            .ToTask(cancellationToken).WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
        await Assert.That(value).IsEqualTo(42);
        scheduler.AdvanceBy(TimeSpan.FromSeconds(1).Ticks);
        var packet = await received.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
        using var payload = JsonDocument.Parse(packet.ConvertPayloadToString());
        await Assert.That(payload.RootElement.GetProperty("value").GetSingle()).IsEqualTo(42);
        await Assert.That(simulator.ReadCount > 0).IsTrue();
        await broker.StopAsync();
    }

    [Test]
    public async Task Listing66_PublishesSampledValidTemperatureToBroker(CancellationToken cancellationToken)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        using var broker = new MqttServerFactory().CreateMqttServer(new MqttServerOptionsBuilder()
            .WithDefaultEndpoint().WithDefaultEndpointPort(port).Build());
        var received = new TaskCompletionSource<MqttApplicationMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        broker.InterceptingPublishAsync += args =>
        {
            received.TrySetResult(args.ApplicationMessage);
            return Task.CompletedTask;
        };
        await broker.StartAsync();
        using var client = new MqttClientFactory().CreateMqttClient();
        await client.ConnectAsync(new MqttClientOptionsBuilder().WithTcpServer("127.0.0.1", port)
            .WithClientId("s7-temperature-publisher").Build(), cancellationToken);
        var scheduler = new TestScheduler();
        using var input = new Subject<float>();
        var error = new TaskCompletionSource<MqttApplicationMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var publisher = new S7TemperaturePublisher(input, Observable.Return(client), scheduler,
            exception => error.TrySetException(exception));
        input.OnNext(-50);
        input.OnNext(250);
        scheduler.AdvanceBy(TimeSpan.FromSeconds(1).Ticks);
        await Assert.That(received.Task.IsCompleted).IsFalse();
        input.OnNext(42);
        input.OnNext(43);
        scheduler.AdvanceBy(TimeSpan.FromSeconds(1).Ticks);
        var completed = await Task.WhenAny(received.Task, error.Task)
            .WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
        var packet = await completed;
        await Assert.That(packet.Topic).IsEqualTo("factory/line1/temperature");
        await Assert.That(packet.QualityOfServiceLevel).IsEqualTo(MqttQualityOfServiceLevel.AtLeastOnce);
        await Assert.That(packet.Retain).IsFalse();
        using var payload = JsonDocument.Parse(packet.ConvertPayloadToString());
        await Assert.That(payload.RootElement.GetProperty("value").GetSingle()).IsEqualTo(43);
        await Assert.That(payload.RootElement.GetProperty("utc").GetDateTimeOffset()).IsEqualTo(scheduler.Now);
        publisher.Dispose();
        await Assert.That(input.HasObservers).IsFalse();
        await broker.StopAsync();
    }

    [Test]
    public async Task Listing66_PropagatesSourceFailure()
    {
        var scheduler = new TestScheduler();
        var expected = new InvalidOperationException("PLC disconnected");
        var result = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var client = new MqttClientFactory().CreateMqttClient();
        using var publisher = new S7TemperaturePublisher(Observable.Throw<float>(expected),
            Observable.Return(client), scheduler, exception => result.TrySetResult(exception));
        await Assert.That(await result.Task.WaitAsync(TimeSpan.FromSeconds(10))).IsEqualTo(expected);
    }

    [Test]
    public async Task Listing67_IndexesAndLiveViewFollowSiteChanges()
    {
        var scheduler = Scheduler.Default;
        var index = DeviceIndexes.Create();
        var snapshot = new DeviceSnapshot("pump-42", "manchester", "line1", "cell1", 1, 42);
        index.AddOrUpdate(snapshot.DeviceId, snapshot);
        await Assert.That(index.GetValuesBySecondaryIndex("BySite", "manchester").Single()).IsEqualTo(snapshot);
        await Assert.That(index.GetValuesBySecondaryIndex("ByLine", "line1").Count()).IsEqualTo(1);
        await Assert.That(index.GetValuesBySecondaryIndex("ByCell", "cell1").Count()).IsEqualTo(1);
        using var view = index.CreateViewBySecondaryIndex<string>("BySite", "manchester", scheduler, 50);
        await Assert.That(view.Count).IsEqualTo(1);
        var changed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        view.CollectionChanged += (_, _) =>
        {
            if (view.Count == 0) changed.TrySetResult();
        };
        index.AddOrUpdate(snapshot.DeviceId, snapshot with { Site = "london" });
        await changed.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await Assert.That(index.GetValuesBySecondaryIndex("BySite", "manchester").Count()).IsEqualTo(0);
        await Assert.That(view.Count).IsEqualTo(0);
        DeviceIndexes.Demonstrate(snapshot, scheduler);
    }

    [Test]
    public async Task Listing68_HeartbeatResetsTimeoutAndErrorsPropagate()
    {
        var scheduler = new TestScheduler();
        using var heartbeats = new Subject<Unit>();
        var observer = scheduler.CreateObserver<bool>();
        using var subscription = Freshness.Observe(heartbeats, scheduler, TimeSpan.FromTicks(50)).Subscribe(observer);
        scheduler.AdvanceTo(100);
        heartbeats.OnNext(Unit.Default);
        scheduler.AdvanceTo(140);
        heartbeats.OnNext(Unit.Default);
        scheduler.AdvanceTo(189);
        await Assert.That(observer.Messages.Count).IsEqualTo(2);
        scheduler.AdvanceTo(190);
        await Assert.That(observer.Messages.Last().Time).IsEqualTo(190);
        await Assert.That(observer.Messages.Last().Value.Value).IsFalse();
        var expected = new IOException("heartbeat failed");
        heartbeats.OnError(expected);
        await Assert.That(observer.Messages.Last().Value.Exception).IsEqualTo(expected);
    }

    [Test]
    public async Task Listing69_FiltersTemperaturesAndStopsAfterDisposal()
    {
        using var sensor = new Subject<TemperatureSample>();
        var processed = new List<TemperatureSample>();
        using var subscription = TemperatureProcessing.Connect(sensor, processed.Add);
        foreach (double value in new[] { -40d, -39d, 249d, 250d })
            sensor.OnNext(new TemperatureSample("pump-1", 1, value));
        await Assert.That(processed.Select(sample => sample.Celsius).SequenceEqual([-39d, 249d])).IsTrue();
        subscription.Dispose();
        sensor.OnNext(new TemperatureSample("pump-1", 2, 20));
        await Assert.That(processed.Count).IsEqualTo(2);
        await Assert.That(sensor.HasObservers).IsFalse();
    }

    [Test]
    public async Task Listing70_ReadsBigEndianAndDropsMissingOrZeroIds()
    {
        ReadOnlyMemory<byte>[] frames = [new byte[] { 1 }, new byte[] { 0, 0 }, new byte[] { 0x12, 0x34 }];
        var ids = await ModbusHeaders.TransactionIds(frames.ToObservable()).ToArray();
        await Assert.That(ids.SequenceEqual([(ushort)0x1234])).IsTrue();
        await Assert.That(ModbusHeaders.TryReadModbusHeader([], out ushort invalid)).IsFalse();
        await Assert.That(invalid).IsEqualTo((ushort)0);
    }

    [Test]
    public async Task Listing71_DeduplicatesBeforeAllocatingRows()
    {
        var time = DateTimeOffset.UnixEpoch;
        var first = new DeviceReading("pump-1", 42, time);
        var rows = await DeviceRows.Observe(new[] { first, first, first with { LastSeenUtc = time.AddSeconds(1) } }
            .ToObservable()).ToArray();
        await Assert.That(rows.Length).IsEqualTo(2);
        await Assert.That(rows[0].DeviceId).IsEqualTo("pump-1");
        await Assert.That(rows[0].DisplayName).IsEqualTo("pump-1");
        await Assert.That(rows[0].Value).IsEqualTo(42);
        await Assert.That(rows[1].LastSeenUtc).IsEqualTo(time.AddSeconds(1));
    }

    [Test]
    public async Task Listing72_ValueReadingsUpdateReactiveReferenceState()
    {
        var state = new PumpState();
        int notifications = 0;
        state.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(PumpState.PressureBar)) notifications++;
        };
        using var readings = new Subject<PressureReading>();
        using var connection = state.Connect(readings);
        readings.OnNext(new PressureReading("pump-1", 2.5, 10));
        readings.OnNext(new PressureReading("pump-1", 2.5, 20));
        await Assert.That(state.PressureBar).IsEqualTo(2.5);
        await Assert.That(notifications).IsEqualTo(1);
        connection.Dispose();
        readings.OnNext(new PressureReading("pump-1", 3.5, 30));
        await Assert.That(state.PressureBar).IsEqualTo(2.5);
    }

    [Test]
    public async Task Listing73_ParsesMemorySynchronouslyWithoutRetainingSpan()
    {
        ReadOnlyMemory<byte> payload = JsonSerializer.SerializeToUtf8Bytes(new TelemetrySample("pump-1", 42));
        var sample = await TelemetryPayloads.Parse(Observable.Return(payload)).SingleAsync();
        await Assert.That(sample).IsEqualTo(new TelemetrySample("pump-1", 42));
        await Assert.That(async () => await TelemetryPayloads.Parse(
            Observable.Return<ReadOnlyMemory<byte>>("null"u8.ToArray())).SingleAsync()).Throws<JsonException>();
    }

    [Test]
    public async Task Listing74_FiltersAndSchedulesDeduplicatedSummaries()
    {
        var scheduler = new TestScheduler();
        var rows = new PumpRows();
        using var readings = new Subject<DeviceReading>();
        using var connection = rows.Connect(readings, scheduler);
        var reading = new DeviceReading("pump-1", 42, DateTimeOffset.UnixEpoch);
        readings.OnNext(reading with { IsValid = false });
        readings.OnNext(reading);
        readings.OnNext(reading);
        await Assert.That(rows.UpdateCount).IsEqualTo(0);
        scheduler.AdvanceBy(10);
        await Assert.That(rows.UpdateCount).IsEqualTo(1);
        await Assert.That(rows.Rows["pump-1"]).IsEqualTo(new PumpSummary("pump-1", 42));
    }

    [Test]
    public async Task Listing75_ReadsToCompletionAndReleasesFile(CancellationToken cancellationToken)
    {
        string path = Path.Combine(Path.GetTempPath(), $"reactive-lines-{Guid.NewGuid():N}.txt");
        try
        {
            await File.WriteAllLinesAsync(path, ["one", "two"], cancellationToken);
            var lines = await FileLines.ReadLines(path).ToArray();
            await Assert.That(lines.SequenceEqual(["one", "two"])).IsTrue();
            using var exclusive = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            await Assert.That(exclusive.CanWrite).IsTrue();
        }
        finally { File.Delete(path); }
        await Assert.That(async () => await FileLines.ReadLines(path).ToArray()).Throws<FileNotFoundException>();
    }

    [Test]
    public async Task Listing76_SharesParsingAndDisconnectsLastSubscriber()
    {
        using var raw = new Subject<RawMessage>();
        int subscriptions = 0;
        var tracked = Observable.Create<RawMessage>(observer =>
        {
            subscriptions++;
            return raw.Subscribe(observer);
        });
        var snapshots = SnapshotStreams.Create(tracked);
        var left = new List<DeviceSnapshot>();
        var right = new List<DeviceSnapshot>();
        using var a = snapshots.Subscribe(left.Add);
        using var b = snapshots.Subscribe(right.Add);
        var snapshot = new DeviceSnapshot("pump-1", "manchester", "line1", "cell1", 1, 42);
        void Send(DeviceSnapshot value) => raw.OnNext(new RawMessage(JsonSerializer.SerializeToUtf8Bytes(value)));
        Send(snapshot with { IsUsable = false });
        Send(snapshot);
        Send(snapshot);
        Send(snapshot with { Sequence = 2 });
        await Assert.That(subscriptions).IsEqualTo(1);
        await Assert.That(left.SequenceEqual(right)).IsTrue();
        await Assert.That(left.Count).IsEqualTo(2);
        a.Dispose();
        await Assert.That(raw.HasObservers).IsTrue();
        b.Dispose();
        await Assert.That(raw.HasObservers).IsFalse();
        await Assert.That(async () => await SnapshotStreams.Create(
            Observable.Return(new RawMessage("null"u8.ToArray()))).SingleAsync()).Throws<JsonException>();
    }

    [Test]
    public async Task Listing77_ReturnsClearedBufferOnSuccessAndFailure()
    {
        var pool = new RecordingPool();
        var decoded = PooledFrames.Decode(new byte[] { 0x12, 0x34, 5, 6 }, pool);
        await Assert.That(decoded.TransactionId).IsEqualTo((ushort)0x1234);
        await Assert.That(decoded.Payload.SequenceEqual(new byte[] { 5, 6 })).IsTrue();
        await Assert.That(pool.ReturnCount).IsEqualTo(1);
        await Assert.That(pool.ClearRequested).IsTrue();
        pool.Buffer.AsSpan().Fill(99);
        await Assert.That(decoded.Payload.SequenceEqual(new byte[] { 5, 6 })).IsTrue();
        await Assert.That(() => PooledFrames.Decode(new byte[] { 1 }, pool)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(pool.ReturnCount).IsEqualTo(2);
        var streamed = await PooledFrames.Observe(Observable.Return<ReadOnlyMemory<byte>>(new byte[] { 0, 1, 9 })).SingleAsync();
        await Assert.That(streamed.Payload.Single()).IsEqualTo((byte)9);
    }

    [Test]
    public async Task Listing78_FiltersSortsUpdatesAndDisposesRows()
    {
        using var table = new DeviceTable(ImmediateScheduler.Instance);
        var first = new DeviceReading("pump-1", 42, DateTimeOffset.UnixEpoch);
        table.Update(first);
        table.Update(new DeviceReading("pump-2", 44, DateTimeOffset.UnixEpoch.AddSeconds(1)));
        table.Update(first with { DeviceId = "offline", IsOnline = false });
        await Assert.That(table.Rows.Select(row => row.DeviceId).SequenceEqual(["pump-2", "pump-1"])).IsTrue();
        var original = table.Rows.Single(row => row.DeviceId == "pump-1");
        table.Update(first with { Value = 43, LastSeenUtc = DateTimeOffset.UnixEpoch.AddSeconds(2) });
        await Assert.That(original.IsDisposed).IsTrue();
        await Assert.That(table.Rows[0].Value).IsEqualTo(43);
        var removed = table.Rows[1];
        table.Remove("pump-2");
        await Assert.That(removed.IsDisposed).IsTrue();
        var remaining = table.Rows[0];
        table.Dispose();
        await Assert.That(remaining.IsDisposed).IsTrue();
    }
}

public sealed class RecordingPool : ArrayPool<byte>
{
    public byte[] Buffer { get; } = new byte[32];
    public int ReturnCount { get; private set; }
    public bool ClearRequested { get; private set; }
    public override byte[] Rent(int minimumLength) => Buffer;
    public override void Return(byte[] array, bool clearArray = false)
    {
        ReturnCount++;
        ClearRequested = clearArray;
        if (clearArray) Array.Clear(array);
    }
}

