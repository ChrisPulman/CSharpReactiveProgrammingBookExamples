using Microsoft.Reactive.Testing;
using System.Reactive.Subjects;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class PrimitivesScenarioTests
{
    [Test]
    public async Task AsyncObservers_PersistsBeforeReturning()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"book-readings-{Guid.NewGuid():N}.csv");
        try
        {
            var values = await AsyncObservers.PersistAsync(filePath, CancellationToken.None);
            await Assert.That(values.Single()).IsEqualTo(new DeviceReading("press-1", 42.1));
            await Assert.That(await File.ReadAllTextAsync(filePath)).IsEqualTo("press-1,42.1\n");
        }
        finally { File.Delete(filePath); }
    }
    [Test]
    public async Task AsyncObservers_WritesBeforeAudit()
    {
        var operations = await AsyncObservers.WriteAndAuditAsync(CancellationToken.None);
        await Assert.That(string.Join(",", operations)).IsEqualTo("write:40001=123,audit:40001");
    }
    [Test]
    public async Task ReadingIngestService_FiltersPoorQuality()
    {
        var stored = new List<SensorReading>();
        await using var service = await ReadingIngestService.CreateAsync(
            (reading, _) => { stored.Add(reading); return ValueTask.CompletedTask; }, CancellationToken.None);
        await service.PublishAsync(new("bad", 1, false), CancellationToken.None);
        await service.PublishAsync(new("good", 2, true), CancellationToken.None);
        await Assert.That(stored.Single().Tag).IsEqualTo("good");
    }
    [Test]
    public async Task TemperatureBus_FiltersImpossibleTemperatureAndConverts()
    {
        var values = new List<double>();
        using var bus = new TemperatureBus(values.Add);
        bus.Publish(-300); bus.Publish(100);
        await Assert.That(values.Single()).IsEqualTo(212d);
    }
    [Test]
    public async Task DeviceStatus_UpdatesCurrent()
    {
        using var state = new DeviceStatus();
        await Assert.That(state.Current).IsEqualTo(DeviceConnectionState.Offline);
        state.MarkRunning();
        await Assert.That(state.Current).IsEqualTo(DeviceConnectionState.Running);
    }
    [Test]
    public async Task TemperatureFeed_PublishesAndRejectsAfterDisposal()
    {
        var feed = new TemperatureFeed();
        var values = new List<TemperatureSample>();
        using var sub = feed.Samples.SubscribeSafe(values.Add, error => throw error);
        feed.Publish(new("oven", 20, DateTimeOffset.UnixEpoch, true));
        feed.Dispose(); feed.Dispose();
        await Assert.That(values.Single().Celsius).IsEqualTo(20d);
        await Assert.That(() => feed.Publish(new("oven", 21, DateTimeOffset.UnixEpoch, true))).Throws<ObjectDisposedException>();
    }
    [Test]
    public async Task SnapshotPipeline_FiltersBadChangesAndEmitsFreshSnapshot()
    {
        var scheduler = new TestScheduler();
        using var source = new Subject<DeviceChange>();
        var values = new List<DeviceSnapshot>();
        using var sub = System.ObservableExtensions.Subscribe(SnapshotPipeline.Create(source, scheduler), values.Add);
        source.OnNext(new("bad", 1, DateTimeOffset.UnixEpoch, Quality.Bad));
        source.OnNext(new("good", 2, DateTimeOffset.UnixEpoch, Quality.Good));
        scheduler.AdvanceBy(TimeSpan.FromSeconds(11).Ticks);
        await Assert.That(values.Single().Tag).IsEqualTo("good");
    }
    [Test]
    public async Task UiSequencing_RefreshesOnInjectedSequencer()
    {
        var clock = new VirtualClock();
        var refreshes = 0;
        using var sub = UiSequencing.Refresh(clock, Sequencer.Immediate, () => refreshes++);
        clock.AdvanceBy(TimeSpan.FromSeconds(2));
        await Assert.That(refreshes).IsEqualTo(2);
    }
    [Test]
    public async Task Telemetry_RendersInitialReading()
    {
        using var vm = new TelemetryViewModel();
        using var services = new ServiceCollection().AddLogging().AddSingleton(vm).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<Primitives.Telemetry>();
            return component.ToHtmlString();
        });
        await Assert.That(html).Contains("unknown");
    }
}

