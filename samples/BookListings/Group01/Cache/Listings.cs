using Akavache;
using Akavache.Sqlite3;
using Akavache.SystemTextJson;
using ReactiveUI.Primitives;
using Refit;
using Splat.Builder;
using System.Net;
using System.Net.Http.Json;

namespace BookListings.Cache;

// Listing 13: a generated transport boundary, with cancellation.
public interface IDeviceApi
{
    [Get("/api/devices/{id}")]
    Task<DeviceDto> GetAsync(string id, CancellationToken cancellationToken = default);
}

public static class DeviceClient
{
    public static IDeviceApi CreateClient(HttpClient httpClient) =>
        RestService.ForGenerated<IDeviceApi>(httpClient, DeviceJsonContext.Default);
}

// Listing 14: build an owned cache instance with an explicit serializer.
public static class CacheSetup
{
    // Listing 16: Splat registration configures the application-wide cache.
    public static void InitializeSqlite(string applicationName) =>
        AppBuilder.CreateSplatBuilder()
            .WithAkavacheCacheDatabase<SystemJsonSerializer>(builder =>
                builder.WithApplicationName(applicationName)
                    .WithSqliteProvider()
                    .WithSqliteDefaults(), applicationName);

    public static IAkavacheInstance CreateMemory() =>
        CacheDatabase.CreateBuilder("FactoryScope")
            .WithExecutingAssembly(typeof(IDeviceApi).Assembly)
            .WithSerializer<SystemJsonSerializer>()
            .WithInMemoryDefaults()
            .Build();

    // Listing 16: initialize the native provider before the SQLite defaults.
    public static IAkavacheInstance CreateSqlite(string applicationName) =>
        CacheDatabase.CreateBuilder(applicationName)
            .WithExecutingAssembly(typeof(IDeviceApi).Assembly)
            .WithSerializer<SystemJsonSerializer>()
            .WithSqliteProvider()
            .WithSqliteDefaults()
            .Build();
}

// Listing 15: keep DTOs and transport contracts separate from cache policy.
public interface IDeviceCatalogApi
{
    [Get("/api/devices/{deviceId}")]
    Task<DeviceDto> GetDeviceAsync(string deviceId, CancellationToken cancellationToken = default);
}

public sealed record DeviceDto(string DeviceId, string DisplayName, string Area);

// Listing 17: cache-first reads; explicit refresh replaces the stored value.
public sealed class DeviceCatalogRepository(IDeviceCatalogApi api, IBlobCache cache)
{
    public async Task<DeviceDto> GetDeviceAsync(string deviceId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var cached = await cache.GetObject<DeviceDto>("device:" + deviceId).ToTask();
            if (cached is not null)
                return cached;
        }
        catch (KeyNotFoundException)
        {
            // A missing entry is the only cache error treated as a cache miss.
        }

        return await RefreshAsync(deviceId, cancellationToken);
    }

    public async Task<DeviceDto> RefreshAsync(string deviceId, CancellationToken cancellationToken = default)
    {
        var device = await api.GetDeviceAsync(deviceId, cancellationToken);
        await cache.InsertObject("device:" + deviceId, device,
            DateTimeOffset.UtcNow.AddMinutes(10)).ToTask();
        return device;
    }
}

// A deterministic HTTP transport still exercises Refit's real generated client.
public sealed class DeviceHandler : HttpMessageHandler
{
    public int Requests { get; private set; }
    public bool Offline { get; set; }
    public string Name { get; set; } = "Pump";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests++;
        if (Offline)
            throw new HttpRequestException("Device service offline");
        var id = request.RequestUri!.Segments[^1];
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new DeviceDto(id, Name, "North"))
        });
    }
}










