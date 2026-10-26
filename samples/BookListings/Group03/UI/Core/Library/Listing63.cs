using Akavache;
using Akavache.Core;
using Akavache.Sqlite3;
using Akavache.SystemTextJson;
using Splat.Builder;
using System.Reactive.Linq;

namespace BookListings.UI;

public static class DeviceCache
{
    public static void Initialize() => AppBuilder.CreateSplatBuilder()
        .WithAkavacheCacheDatabase<SystemJsonSerializer>(builder =>
            builder.WithSqliteProvider().WithSqliteDefaults(), "BookListings-UI")
        .Build();
    public static IObservable<DeviceDto?> GetCachedDevice(string id, Func<Task<DeviceDto>> fetch) =>
        CacheDatabase.LocalMachine.GetOrFetchObject($"device:{id}",
            () => Observable.FromAsync(fetch), absoluteExpiration: DateTimeOffset.UtcNow.AddMinutes(5));
}

