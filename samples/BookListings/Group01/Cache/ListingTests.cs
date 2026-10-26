using Akavache;
using ReactiveUI.Primitives;
using Refit;

namespace BookListings.Cache;

public sealed class ListingTests
{
    [Test]
    public async Task SplatSqliteInitialization()
    {
        CacheSetup.InitializeSqlite("FactoryScope-Splat-" + Guid.NewGuid().ToString("N"));
        using var cache = CacheDatabase.LocalMachine;
        var expected = new DeviceDto("7", "Splat pump", "South");
        await cache.InsertObject("device:7", expected).ToTask();
        await Assert.That(await cache.GetObject<DeviceDto>("device:7").ToTask()).IsEqualTo(expected);
    }

    [Test]
    public async Task GeneratedDeviceClient()
    {
        using var handler = new DeviceHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://devices.example") };
        var device = await DeviceClient.CreateClient(http).GetAsync("42");
        await Assert.That(device.DeviceId).IsEqualTo("42");
        await Assert.That(handler.Requests).IsEqualTo(1);
    }

    [Test]
    public async Task MemoryCacheAndCatalogRefresh()
    {
        var instance = CacheSetup.CreateMemory();
        using var cache = instance.LocalMachine!;
        using var handler = new DeviceHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://devices.example") };
        var api = RestService.ForGenerated<IDeviceCatalogApi>(http, DeviceJsonContext.Default);
        var repository = new DeviceCatalogRepository(api, cache);
        var first = await repository.GetDeviceAsync("42");
        handler.Offline = true;
        var offline = await repository.GetDeviceAsync("42");
        await Assert.That(offline).IsEqualTo(first);
        await Assert.That(handler.Requests).IsEqualTo(1);
        handler.Offline = false;
        handler.Name = "Updated pump";
        var refreshed = await repository.RefreshAsync("42");
        await Assert.That(refreshed.DisplayName).IsEqualTo("Updated pump");
        await Assert.That(await repository.GetDeviceAsync("42")).IsEqualTo(refreshed);
        await Assert.That(handler.Requests).IsEqualTo(2);
    }

    [Test]
    public async Task SqliteCachePersistsAcrossInstances()
    {
        var applicationName = "FactoryScope-" + Guid.NewGuid().ToString("N");
        var expected = new DeviceDto("42", "Pump", "North");
        var writer = CacheSetup.CreateSqlite(applicationName);
        using (var writerCache = writer.LocalMachine!)
        {
            await writerCache.InsertObject("device:42", expected).ToTask();
            await writerCache.Flush().ToTask();
        }
        var reader = CacheSetup.CreateSqlite(applicationName);
        using var readerCache = reader.LocalMachine!;
        await Assert.That(await readerCache.GetObject<DeviceDto>("device:42").ToTask()).IsEqualTo(expected);
    }
}






