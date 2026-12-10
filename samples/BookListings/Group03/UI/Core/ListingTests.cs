using System.Net;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using Akavache;
using DynamicData;
using Akavache.Core;
using Microsoft.Reactive.Testing;
using Refit;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;

namespace BookListings.UI;

public sealed class ListingTests
{
    [Test]
    public async Task Listing60_GeneratedPropertiesAndComputedStatus()
    {
        using var vm = new PumpViewModel();
        await Assert.That(vm.StatusText).IsEqualTo("Stopped");
        vm.PressureBar = 3.5;
        vm.IsRunning = true;
        await Assert.That(vm.StatusText).IsEqualTo($"Running at {3.5:F1} bar");
        vm.IsRunning = false;
        await Assert.That(vm.StatusText).IsEqualTo("Stopped");
    }
    [Test]
    public async Task Listing61_LiveRowsAndBoundedExpiry()
    {
        using var rows = new DeviceRows(ImmediateScheduler.Instance);
        var now = DateTimeOffset.UtcNow;
        rows.Update(new("old", true, now));
        rows.Update(new("offline", false, now.AddMinutes(1)));
        rows.Update(new("new", true, now.AddMinutes(2)));
        await Assert.That(rows.Rows.Select(row => row.DeviceId).ToArray()).IsEquivalentTo(new[] { "new", "old" });
        await Assert.That(rows.Rows[0].DeviceId).IsEqualTo("new");
        rows.Update(new("new", false, now));
        await Assert.That(rows.Rows.Count).IsEqualTo(1);
        var scheduler = new TestScheduler();
        using var events = new Subject<DeviceEvent>();
        using var cache = DeviceRows.BoundedEvents(events, scheduler).AsObservableCache();
        for (int i = 0; i < 10_001; i++) events.OnNext(new(i.ToString()));
        scheduler.AdvanceBy(1);
        await Assert.That(cache.Count).IsEqualTo(10_000);
        scheduler.AdvanceBy(TimeSpan.FromMinutes(11).Ticks);
        await Assert.That(cache.Count).IsEqualTo(0);
    }
    [Test]
    public async Task Listing62_RefitSuccessRejectionAndMalformedContent()
    {
        using var handler = new DeviceHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://device.test") };
        var log = new List<string>();
        var service = new DeviceService(RestService.ForGenerated<IDeviceApi>(http, RefitSettings.ForJsonContext(DeviceJsonContext.Default)), log.Add);
        var device = await service.TryGetDeviceAsync("pump", CancellationToken.None);
        await Assert.That(device?.Name).IsEqualTo("Pump");
        await Assert.That(handler.LastPath).IsEqualTo("/api/devices/pump");
        await Assert.That(await service.TryGetDeviceAsync("missing", CancellationToken.None)).IsNull();
        await Assert.That(log.Count).IsEqualTo(1);
        await Assert.That(await service.TryGetDeviceAsync("malformed", CancellationToken.None)).IsNull();
        await Assert.That(log.Count).IsEqualTo(2);
        await Assert.That(log[0]).Contains("NotFound");
        await Assert.That(log[1]).Contains("invalid content");
    }
    [Test]
    public async Task Listing63_SqliteCacheHitAndInvalidate()
    {
        DeviceCache.Initialize();
        string id = Guid.NewGuid().ToString("N");
        int fetchCount = 0;
        Task<DeviceDto> Fetch() { fetchCount++; return Task.FromResult(new DeviceDto(id, "Cached pump")); }
        var first = await DeviceCache.GetCachedDevice(id, Fetch);
        await Assert.That(first?.Name).IsEqualTo("Cached pump");
        var second = await DeviceCache.GetCachedDevice(id, Fetch);
        await Assert.That(first).IsEqualTo(second);
        await Assert.That(fetchCount).IsEqualTo(1);
        await CacheDatabase.LocalMachine.Invalidate($"device:{id}");
        await DeviceCache.GetCachedDevice(id, Fetch);
        await Assert.That(fetchCount).IsEqualTo(2);
        await CacheDatabase.LocalMachine.Invalidate($"device:{id}");
    }
    [Test]
    public async Task Listing64_ViewDisposalDetachesLeanSignalAdapter()
    {
        using var source = new PressureSource();
        var panel = new PressurePanel(source);
        source.Publish(2);
        await Assert.That(panel.DisplayedPressure).IsEqualTo(2);
        panel.Dispose();
        source.Publish(8);
        await Assert.That(panel.DisplayedPressure).IsEqualTo(2);
    }

}

public sealed class DeviceHandler : HttpMessageHandler
{
    public string? LastPath { get; private set; }
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        LastPath = request.RequestUri?.AbsolutePath;
        var status = LastPath == "/api/devices/missing" ? HttpStatusCode.NotFound : HttpStatusCode.OK;
        var content = LastPath == "/api/devices/malformed" ? "broken-json" : "{\"id\":\"pump\",\"name\":\"Pump\"}";
        return Task.FromResult(new HttpResponseMessage(status) { RequestMessage = request, Content = new StringContent(content, Encoding.UTF8, "application/json") });
    }
}






