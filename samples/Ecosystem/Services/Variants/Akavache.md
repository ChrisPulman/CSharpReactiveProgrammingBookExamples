# Akavache package lessons (v13.0.0)

The release snapshot is [v13.0.0](https://github.com/reactiveui/Akavache/releases/tag/v13.0.0), commit `879c4a8e1318c62c84f619e698f46f0e8a118290`. These lessons use this source revision rather than the historical BlobCache-only API. The evaluated inventory contains **20 packable projects**, covering ten lean/System.Reactive pairs. No separate platform package or CacheProvider package is produced by this revision: native providers ship through Sqlite3/EncryptedSqlite3 dependencies, and the same projects target desktop and mobile frameworks.

Every project was evaluated with `dotnet msbuild <project> -getProperty:IsPackable,PackageId,TargetFrameworks,TargetFramework,Version`. Inspect the [release source projects](https://github.com/reactiveui/Akavache/tree/879c4a8e1318c62c84f619e698f46f0e8a118290/src) for producer definitions, including non-packable projects. Raw evaluation reports Version 1.0.0 because MinVer's build target has not run; **13.0.0 is the tagged release/package version**, not a claim that raw evaluation computed it. Target framework lists are the actual Windows-host evaluation; Apple and Android applications also require their platform workloads.

## Running a lesson

Create a separate .NET 10 console project for each console lesson with `dotnet new console --framework net10.0`. Install the exact packages listed in its setup. Copy its using directives and body to Program.cs, followed by the common types below. Settings and drawing add their displayed adapter or platform prerequisite. Only use packages from the chosen family: package IDs put Reactive at the end, but namespaces put Reactive immediately after Akavache.

All short operations below run through this BCL-only observable bridge. It waits for completion, propagates errors, and disposes the subscription. It intentionally consumes only finite operations; a settings stream stays subscribed separately.

```csharp
public sealed record Order(int Id, string Status);

public static class Lesson
{
    public static async Task<T> Run<T>(IObservable<T> operation)
    {
        var observer = new CompletionObserver<T>();
        using var subscription = operation.Subscribe(observer);
        return await observer.Completion;
    }

    private sealed class CompletionObserver<T> : IObserver<T>
    {
        private readonly TaskCompletionSource<T> _completion =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private T _last = default!;
        private bool _seen;
        public Task<T> Completion => _completion.Task;
        public void OnNext(T value) { _last = value; _seen = true; }
        public void OnError(Exception error) => _completion.TrySetException(error);
        public void OnCompleted()
        {
            if (_seen) _completion.TrySetResult(_last);
            else _completion.TrySetException(new InvalidOperationException("No result."));
        }
    }
}
```

This file is source-reviewed teaching material. Console snippets and platform-only lessons are not represented as a successful platform build. The runnable Services sample and its tests provide a narrower integration check.

## Akavache

**Purpose:** Core blob/object cache contracts, in-memory implementation, builders and instance ownership. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready"),
    cache.Scheduler.Now.AddMinutes(5)));
var order = await Lesson.Run(cache.GetObject<Order>("order:42"));
Console.WriteLine(order?.Status);
await Lesson.Run(cache.InvalidateObject<Order>("order:42"));
```

The write observable must complete before the read starts. The explicit key namespaces the order; the expiration is an absolute instant in the cache scheduler's clock. Invalidation is a separate operation, and a subsequent read reports a cache miss through OnError. InMemoryBlobCache stores serialized bytes, so this exercises the same serialization boundary as persistence rather than retaining your original object.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [InMemoryBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Core/InMemoryBlobCache.cs), [InMemoryBlobCacheBase.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Core/InMemoryBlobCacheBase.cs). The project and shared build properties establish the lean contract.

## Akavache.Drawing

**Purpose:** Splat.Drawing bitmap decoding, image size, fallback, thumbnail creation and image cache helpers. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.Drawing --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;
using Akavache.Drawing;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
var png = await File.ReadAllBytesAsync("fixture.png");
await Lesson.Run(cache.Insert("image:source", png));
var size = await Lesson.Run(cache.GetImageSize("image:source"));
Console.WriteLine(size);
await Lesson.Run(cache.CreateAndCacheThumbnail("image:source", "image:thumb", 64, 64));
using var thumbnail = await Lesson.Run(cache.LoadImage("image:thumb"));
var thumbnailBytes = await Lesson.Run(thumbnail.ImageToBytes());
Console.WriteLine(thumbnailBytes.Length);
await Lesson.Run(cache.ClearImageCache(key => key.StartsWith("image:", StringComparison.Ordinal)));
```

Run inside a platform host that has registered a Splat.Drawing bitmap loader, and place a real PNG at fixture.png. The cache first stores the encoded source bytes; GetImageSize decodes them through the loader. CreateAndCacheThumbnail writes a new key, and LoadImage plus ImageToBytes confirms it can be decoded and encoded. Dispose decoded bitmaps according to the loader contract. This package supplies image operations, while the host supplies the platform bitmap implementation.

**Combination lesson:** Install the matching HttpDownloader and Sqlite3 leaves. Download fixture.png under image:source with DownloadUrl, create the thumbnail after the download completes, then reopen the file and LoadImage(image:thumb). This composes transport, persistence and platform decoding.

**Source evidence:** [BitmapImageExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Drawing/BitmapImageExtensions.cs), [ImageCacheExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Drawing/ImageCacheExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.Drawing.Reactive

**Purpose:** Splat.Drawing bitmap decoding, image size, fallback, thumbnail creation and image cache helpers. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.Drawing.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;
using Akavache.Reactive.Drawing;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
var png = await File.ReadAllBytesAsync("fixture.png");
await Lesson.Run(cache.Insert("image:source", png));
var size = await Lesson.Run(cache.GetImageSize("image:source"));
Console.WriteLine(size);
await Lesson.Run(cache.CreateAndCacheThumbnail("image:source", "image:thumb", 64, 64));
using var thumbnail = await Lesson.Run(cache.LoadImage("image:thumb"));
var thumbnailBytes = await Lesson.Run(thumbnail.ImageToBytes());
Console.WriteLine(thumbnailBytes.Length);
await Lesson.Run(cache.ClearImageCache(key => key.StartsWith("image:", StringComparison.Ordinal)));
```

Run inside a platform host that has registered a Splat.Drawing bitmap loader, and place a real PNG at fixture.png. The cache first stores the encoded source bytes; GetImageSize decodes them through the loader. CreateAndCacheThumbnail writes a new key, and LoadImage plus ImageToBytes confirms it can be decoded and encoded. Dispose decoded bitmaps according to the loader contract. This package supplies image operations, while the host supplies the platform bitmap implementation.

**Combination lesson:** Install the matching HttpDownloader and Sqlite3 leaves. Download fixture.png under image:source with DownloadUrl, create the thumbnail after the download completes, then reopen the file and LoadImage(image:thumb). This composes transport, persistence and platform decoding.

**Source evidence:** [BitmapImageExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Drawing/BitmapImageExtensions.cs), [ImageCacheExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Drawing/ImageCacheExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Drawing.Reactive/Akavache.Drawing.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.EncryptedSqlite3

**Purpose:** SQLCipher-backed secure persistent cache and encrypted SQLite provider. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.EncryptedSqlite3 --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;
using Akavache.Core;
using Akavache.EncryptedSqlite3;

var builder = new AkavacheBuilder();
builder.WithEncryptedSqliteProvider();
var path = Path.Combine(Path.GetTempPath(), $"secure-{Guid.NewGuid():N}.db");
var password = Environment.GetEnvironmentVariable("LESSON_CACHE_PASSWORD")
    ?? throw new InvalidOperationException("Set LESSON_CACHE_PASSWORD.");
using (var secure = new EncryptedSqliteBlobCache(path, password, new SystemJsonSerializer()))
{
    await Lesson.Run(secure.InsertObject("order:42", new Order(42, "ready")));
    await Lesson.Run(secure.Flush());
}
using (var reopened = new EncryptedSqliteBlobCache(path, password, new SystemJsonSerializer()))
    Console.WriteLine((await Lesson.Run(reopened.GetObject<Order>("order:42")))?.Status);
```

The package compiles the shared SQLite source with ENCRYPTED and supplies the SQLCipher native bundle. The password constructor applies PRAGMA key. Use the same password on reopening and await all operations before closing handles. Run this as a separate process from the plain SQLite lesson: the native provider is process-wide. This lesson demonstrates encrypted storage, not password management; the host supplies the password through its secret mechanism.

**Combination lesson:** Compose this cache with a serializer and an injected application repository. Fetch an Order once through a local HTTP fixture, await InsertObject, reopen the database, then read the same order without calling the fixture. Use separate processes for plain and encrypted native providers.

**Source evidence:** [SqliteBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/SqliteBlobCache.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.EncryptedSqlite3/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.EncryptedSqlite3.Reactive

**Purpose:** SQLCipher-backed secure persistent cache and encrypted SQLite provider. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.EncryptedSqlite3.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;
using Akavache.Reactive.Core;
using Akavache.Reactive.EncryptedSqlite3;

var builder = new AkavacheBuilder();
builder.WithEncryptedSqliteProvider();
var path = Path.Combine(Path.GetTempPath(), $"secure-{Guid.NewGuid():N}.db");
var password = Environment.GetEnvironmentVariable("LESSON_CACHE_PASSWORD")
    ?? throw new InvalidOperationException("Set LESSON_CACHE_PASSWORD.");
using (var secure = new EncryptedSqliteBlobCache(path, password, new SystemJsonSerializer()))
{
    await Lesson.Run(secure.InsertObject("order:42", new Order(42, "ready")));
    await Lesson.Run(secure.Flush());
}
using (var reopened = new EncryptedSqliteBlobCache(path, password, new SystemJsonSerializer()))
    Console.WriteLine((await Lesson.Run(reopened.GetObject<Order>("order:42")))?.Status);
```

The package compiles the shared SQLite source with ENCRYPTED and supplies the SQLCipher native bundle. The password constructor applies PRAGMA key. Use the same password on reopening and await all operations before closing handles. Run this as a separate process from the plain SQLite lesson: the native provider is process-wide. This lesson demonstrates encrypted storage, not password management; the host supplies the password through its secret mechanism.

**Combination lesson:** Compose this cache with a serializer and an injected application repository. Fetch an Order once through a local HTTP fixture, await InsertObject, reopen the database, then read the same order without calling the fixture. Use separate processes for plain and encrypted native providers.

**Source evidence:** [SqliteBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/SqliteBlobCache.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.EncryptedSqlite3/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.EncryptedSqlite3.Reactive/Akavache.EncryptedSqlite3.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.HttpDownloader

**Purpose:** Cached HTTP downloads, headers, explicit fetch policy and image-byte download helpers. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.HttpDownloader --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
var uri = new Uri("http://localhost:5080/catalog.json");
var expires = cache.Scheduler.Now.AddMinutes(2);
var first = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, false, expires));
var second = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, false, expires));
Console.WriteLine(System.Text.Encoding.UTF8.GetString(second));
var refreshed = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, true, expires));
Console.WriteLine(refreshed.Length);
```

Serve a small catalog.json from a local HTTP fixture at port 5080 before running. The first call downloads and caches the bytes under an explicit key. The second should return that cached response without another request; use the fixture's request count to observe this. fetchAlways true forces a refresh. Await completion and observe errors so transport failures remain visible. Include identity, tenant and representation in keys for real services to avoid sharing one user's response with another.

**Combination lesson:** Replace the InMemoryBlobCache with the matching Sqlite3 leaf and the same serializer. Download catalog:v1, await Flush, close and reopen the file, and make the second DownloadUrl call. Observe the fixture request count to distinguish persistent cache hits from HTTP refreshes.

**Source evidence:** [HttpExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.HttpDownloader/HttpExtensions.cs), [RelativeTimeDownloadExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.HttpDownloader/RelativeTimeDownloadExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.HttpDownloader.Reactive

**Purpose:** Cached HTTP downloads, headers, explicit fetch policy and image-byte download helpers. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.HttpDownloader.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
var uri = new Uri("http://localhost:5080/catalog.json");
var expires = cache.Scheduler.Now.AddMinutes(2);
var first = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, false, expires));
var second = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, false, expires));
Console.WriteLine(System.Text.Encoding.UTF8.GetString(second));
var refreshed = await Lesson.Run(cache.DownloadUrl("catalog:v1", uri, true, expires));
Console.WriteLine(refreshed.Length);
```

Serve a small catalog.json from a local HTTP fixture at port 5080 before running. The first call downloads and caches the bytes under an explicit key. The second should return that cached response without another request; use the fixture's request count to observe this. fetchAlways true forces a refresh. Await completion and observe errors so transport failures remain visible. Include identity, tenant and representation in keys for real services to avoid sharing one user's response with another.

**Combination lesson:** Replace the InMemoryBlobCache with the matching Sqlite3 leaf and the same serializer. Download catalog:v1, await Flush, close and reopen the file, and make the second DownloadUrl call. Observe the fixture request count to distinguish persistent cache hits from HTTP refreshes.

**Source evidence:** [HttpExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.HttpDownloader/HttpExtensions.cs), [RelativeTimeDownloadExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.HttpDownloader/RelativeTimeDownloadExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.HttpDownloader.Reactive/Akavache.HttpDownloader.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.NewtonsoftJson

**Purpose:** Newtonsoft JSON and BSON serializers and builder registration extensions. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.NewtonsoftJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.NewtonsoftJson;

var serializer = new NewtonsoftSerializer();
var original = new Order(42, "ready");
var bytes = serializer.Serialize(original);
Console.WriteLine(serializer.Deserialize<Order>(bytes)?.Status);
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", original));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
var bson = new NewtonsoftBsonSerializer();
Console.WriteLine(bson.Deserialize<Order>(bson.Serialize(original))?.Status);
```

The package contains both JSON and BSON implementations. The first round trip establishes the serializer contract without involving cache scheduling; the second verifies the cache consumes that serializer instance. The final line exercises the BSON sibling on the same document. Builder applications can register WithSerializerNewtonsoftJson(settings) or WithSerializerNewtonsoftBson(settings) before creating caches. Do not switch the representation of an existing store without deciding how old entries are read.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [NewtonsoftSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/NewtonsoftSerializer.cs), [NewtonsoftBsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/NewtonsoftBsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.NewtonsoftJson.Reactive

**Purpose:** Newtonsoft JSON and BSON serializers and builder registration extensions. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.NewtonsoftJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.NewtonsoftJson;

var serializer = new NewtonsoftSerializer();
var original = new Order(42, "ready");
var bytes = serializer.Serialize(original);
Console.WriteLine(serializer.Deserialize<Order>(bytes)?.Status);
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", original));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
var bson = new NewtonsoftBsonSerializer();
Console.WriteLine(bson.Deserialize<Order>(bson.Serialize(original))?.Status);
```

The package contains both JSON and BSON implementations. The first round trip establishes the serializer contract without involving cache scheduling; the second verifies the cache consumes that serializer instance. The final line exercises the BSON sibling on the same document. Builder applications can register WithSerializerNewtonsoftJson(settings) or WithSerializerNewtonsoftBson(settings) before creating caches. Do not switch the representation of an existing store without deciding how old entries are read.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [NewtonsoftSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/NewtonsoftSerializer.cs), [NewtonsoftBsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/NewtonsoftBsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.NewtonsoftJson.Reactive/Akavache.NewtonsoftJson.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.Reactive

**Purpose:** Core blob/object cache contracts, in-memory implementation, builders and instance ownership. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready"),
    cache.Scheduler.Now.AddMinutes(5)));
var order = await Lesson.Run(cache.GetObject<Order>("order:42"));
Console.WriteLine(order?.Status);
await Lesson.Run(cache.InvalidateObject<Order>("order:42"));
```

The write observable must complete before the read starts. The explicit key namespaces the order; the expiration is an absolute instant in the cache scheduler's clock. Invalidation is a separate operation, and a subsequent read reports a cache miss through OnError. InMemoryBlobCache stores serialized bytes, so this exercises the same serialization boundary as persistence rather than retaining your original object.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [InMemoryBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Core/InMemoryBlobCache.cs), [InMemoryBlobCacheBase.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Core/InMemoryBlobCacheBase.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Reactive/Akavache.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.Settings

**Purpose:** Observable settings storage with initialized streams, persistence and builder-managed stores. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.Settings --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;
using Akavache.Settings.Core;
using ReactiveUI.Primitives;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
using var settings = new LessonSettings(cache);
using var observation = settings.Enabled.Subscribe(new PrintObserver<bool>());
await Lesson.Run(settings.Initialize());
await Lesson.Run(settings.SetEnabled(false));
Console.WriteLine("The observer saw the default and the saved false value.");

public sealed class LessonSettings : SettingsStorage
{
    public LessonSettings(IBlobCache cache) : base("lesson", cache) { }
    public IObservable<bool> Enabled => GetOrCreateObservable(true);
    public IObservable<RxVoid> SetEnabled(bool value) => SetObservable(value, nameof(Enabled));
}
public sealed class PrintObserver<T> : IObserver<T>
{
    public void OnNext(T value) => Console.WriteLine(value);
    public void OnError(Exception error) => Console.WriteLine(error);
    public void OnCompleted() { }
}
```

The small storage adapter below uses the package's protected extension points; application services should hold it through composition. GetOrCreateObservable exposes the current value and subsequent changes. Register the observable property before Initialize so the stream exists to be loaded; observing alone does not load persisted data. SetObservable returns an operation that must complete to guarantee persistence. Recreate the adapter over the same cache and initialize to observe the saved value rather than only its default.

**Combination lesson:** Use the matching Sqlite3 cache as the LessonSettings constructor argument. Save false, close both settings and cache, reopen the database and initialize a new LessonSettings. The initial default may emit first; the loaded false value should follow. Keep the adapter separate from the view model.

**Source evidence:** [SettingsStorage.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Settings/Core/SettingsStorage.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Settings/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.Settings.Reactive

**Purpose:** Observable settings storage with initialized streams, persistence and builder-managed stores. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.Settings.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;
using Akavache.Reactive.Settings.Core;
using System.Reactive;

using var cache = new InMemoryBlobCache(new SystemJsonSerializer());
using var settings = new LessonSettings(cache);
using var observation = settings.Enabled.Subscribe(new PrintObserver<bool>());
await Lesson.Run(settings.Initialize());
await Lesson.Run(settings.SetEnabled(false));
Console.WriteLine("The observer saw the default and the saved false value.");

public sealed class LessonSettings : SettingsStorage
{
    public LessonSettings(IBlobCache cache) : base("lesson", cache) { }
    public IObservable<bool> Enabled => GetOrCreateObservable(true);
    public IObservable<Unit> SetEnabled(bool value) => SetObservable(value, nameof(Enabled));
}
public sealed class PrintObserver<T> : IObserver<T>
{
    public void OnNext(T value) => Console.WriteLine(value);
    public void OnError(Exception error) => Console.WriteLine(error);
    public void OnCompleted() { }
}
```

The small storage adapter below uses the package's protected extension points; application services should hold it through composition. GetOrCreateObservable exposes the current value and subsequent changes. Register the observable property before Initialize so the stream exists to be loaded; observing alone does not load persisted data. SetObservable returns an operation that must complete to guarantee persistence. Recreate the adapter over the same cache and initialize to observe the saved value rather than only its default.

**Combination lesson:** Use the matching Sqlite3 cache as the LessonSettings constructor argument. Save false, close both settings and cache, reopen the database and initialize a new LessonSettings. The initial default may emit first; the loaded false value should follow. Keep the adapter separate from the view model.

**Source evidence:** [SettingsStorage.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Settings/Core/SettingsStorage.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Settings/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Settings.Reactive/Akavache.Settings.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.Sqlite3

**Purpose:** Persistent SQLite cache with native SQLitePCLRaw provider, queued operations and WAL checkpointing. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.Sqlite3 --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;
using Akavache.Sqlite3;

SQLitePCL.Batteries_V2.Init();
var path = Path.Combine(Path.GetTempPath(), $"akavache-{Guid.NewGuid():N}.db");
using (var cache = new SqliteBlobCache(path, new SystemJsonSerializer()))
{
    await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready")));
    await Lesson.Run(cache.Flush());
}
using (var reopened = new SqliteBlobCache(path, new SystemJsonSerializer()))
{
    var order = await Lesson.Run(reopened.GetObject<Order>("order:42"));
    Console.WriteLine(order?.Status);
    await Lesson.Run(reopened.InvalidateObject<Order>("order:42"));
}
```

Closing and reopening the same file demonstrates persistence. Initialize the native provider before constructing the cache. Await each cache operation: the implementation dispatches database work to its queue. Flush requests a passive checkpoint; dispose owns shutdown. Reopening after a completed write should return ready. Delete the isolated temporary database and its sidecar files after all handles close. SQLite expiration uses an internal TimeProvider; changing its public scheduler alone does not provide virtual time.

**Combination lesson:** Compose this cache with a serializer and an injected application repository. Fetch an Order once through a local HTTP fixture, await InsertObject, reopen the database, then read the same order without calling the fixture. Use separate processes for plain and encrypted native providers.

**Source evidence:** [SqliteBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/SqliteBlobCache.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.Sqlite3.Reactive

**Purpose:** Persistent SQLite cache with native SQLitePCLRaw provider, queued operations and WAL checkpointing. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.Sqlite3.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;
using Akavache.Reactive.Sqlite3;

SQLitePCL.Batteries_V2.Init();
var path = Path.Combine(Path.GetTempPath(), $"akavache-{Guid.NewGuid():N}.db");
using (var cache = new SqliteBlobCache(path, new SystemJsonSerializer()))
{
    await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready")));
    await Lesson.Run(cache.Flush());
}
using (var reopened = new SqliteBlobCache(path, new SystemJsonSerializer()))
{
    var order = await Lesson.Run(reopened.GetObject<Order>("order:42"));
    Console.WriteLine(order?.Status);
    await Lesson.Run(reopened.InvalidateObject<Order>("order:42"));
}
```

Closing and reopening the same file demonstrates persistence. Initialize the native provider before constructing the cache. Await each cache operation: the implementation dispatches database work to its queue. Flush requests a passive checkpoint; dispose owns shutdown. Reopening after a completed write should return ready. Delete the isolated temporary database and its sidecar files after all handles close. SQLite expiration uses an internal TimeProvider; changing its public scheduler alone does not provide virtual time.

**Combination lesson:** Compose this cache with a serializer and an injected application repository. Fetch an Order once through a local HTTP fixture, await InsertObject, reopen the database, then read the same order without calling the fixture. Use separate processes for plain and encrypted native providers.

**Source evidence:** [SqliteBlobCache.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/SqliteBlobCache.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.Sqlite3.Reactive/Akavache.Sqlite3.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.SystemTextJson

**Purpose:** System.Text.Json object serialization, configurable options and explicit AOT metadata helpers. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;

var serializer = new SystemJsonSerializer
{
    Options = new System.Text.Json.JsonSerializerOptions
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    }
};
var encoded = serializer.Serialize(new Order(42, "ready"));
Console.WriteLine(System.Text.Encoding.UTF8.GetString(encoded));
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready")));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
```

The printed JSON uses camelCase. Passing the same configured serializer to the cache makes encoding and decoding a single deliberate policy. GetEffectiveOptions returns the effective configuration. For Native AOT use the explicit static SerializeAot<T>(value, JsonTypeInfo<T>) and DeserializeAot<T>(bytes, JsonTypeInfo<T>) APIs with generated metadata; this reflection-based teaching example does not claim to be AOT-safe.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [SystemJsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson/SystemJsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.SystemTextJson.Bson

**Purpose:** BSON compatibility using System.Text.Json object conversion and Newtonsoft BSON wire encoding. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.SystemTextJson.Bson --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;

var serializer = new SystemJsonBsonSerializer();
var document = new Order(42, "ready");
var bytes = serializer.Serialize(document);
Console.WriteLine(bytes.Length);
Console.WriteLine(serializer.Deserialize<Order>(bytes)?.Status);
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", document));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
```

This separates the object contract from its BSON representation. The serializer uses System.Text.Json for object conversion, then Newtonsoft.Json.Bson for encoding. It also contains a JSON fallback path for compatible legacy payloads. Use an object document as shown; BSON is a document format rather than an arbitrary text wrapper. Keep producer and consumer serializer settings consistent when migrating stores.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [SystemJsonBsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Bson/SystemJsonBsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Bson/AkavacheBuilderExtensions.cs). The project and shared build properties establish the lean contract.

## Akavache.SystemTextJson.Bson.Reactive

**Purpose:** BSON compatibility using System.Text.Json object conversion and Newtonsoft BSON wire encoding. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.SystemTextJson.Bson.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;

var serializer = new SystemJsonBsonSerializer();
var document = new Order(42, "ready");
var bytes = serializer.Serialize(document);
Console.WriteLine(bytes.Length);
Console.WriteLine(serializer.Deserialize<Order>(bytes)?.Status);
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", document));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
```

This separates the object contract from its BSON representation. The serializer uses System.Text.Json for object conversion, then Newtonsoft.Json.Bson for encoding. It also contains a JSON fallback path for compatible legacy payloads. Use an object document as shown; BSON is a document format rather than an arbitrary text wrapper. Keep producer and consumer serializer settings consistent when migrating stores.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [SystemJsonBsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Bson/SystemJsonBsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Bson/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Bson.Reactive/Akavache.SystemTextJson.Bson.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.SystemTextJson.Reactive

**Purpose:** System.Text.Json object serialization, configurable options and explicit AOT metadata helpers. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;

var serializer = new SystemJsonSerializer
{
    Options = new System.Text.Json.JsonSerializerOptions
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    }
};
var encoded = serializer.Serialize(new Order(42, "ready"));
Console.WriteLine(System.Text.Encoding.UTF8.GetString(encoded));
using var cache = new InMemoryBlobCache(serializer);
await Lesson.Run(cache.InsertObject("order:42", new Order(42, "ready")));
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Id);
```

The printed JSON uses camelCase. Passing the same configured serializer to the cache makes encoding and decoding a single deliberate policy. GetEffectiveOptions returns the effective configuration. For Native AOT use the explicit static SerializeAot<T>(value, JsonTypeInfo<T>) and DeserializeAot<T>(bytes, JsonTypeInfo<T>) APIs with generated metadata; this reflection-based teaching example does not claim to be AOT-safe.

**Combination lesson:** Replace the in-memory cache in the standalone lesson with the matching Sqlite3 leaf. Save order:42, close the database, reopen it using the same serializer, and verify Id 42 and Status ready. This isolates serializer compatibility from HTTP transport and UI scheduling.

**Source evidence:** [SystemJsonSerializer.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson/SystemJsonSerializer.cs), [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson/AkavacheBuilderExtensions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.SystemTextJson.Reactive/Akavache.SystemTextJson.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.

## Akavache.V10toV11

**Purpose:** Legacy v10 filename compatibility and migration into the current cache schema. This is the lean leaf; completion operations return IObservable<RxVoid> and scheduling accepts ISequencer. The namespace in this lesson is `Akavache`.

**Setup:**

```powershell
dotnet add package Akavache.V10toV11 --version 13.0.0
dotnet add package Akavache.SystemTextJson --version 13.0.0
dotnet add package Akavache.Sqlite3 --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache;
using Akavache.SystemTextJson;
using Akavache.Core;
using Akavache.Sqlite3;
using Akavache.V10toV11;

var builder = new AkavacheBuilder();
builder.WithApplicationName("AkavacheMigrationLesson");
builder.WithSerializerSystemTextJson();
builder.WithSqliteDefaults();
builder.MigrateFromV10();
var instance = builder.Build();
var cache = instance.LocalMachine
    ?? throw new InvalidOperationException("LocalMachine was not configured.");
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Status);
```

Prepare a disposable copy of a v10 application's cache directory with order:42 first; preserve its application name and original serializer contract. Configure the new caches before invoking MigrateFromV10. The source reads old CacheElement rows, writes current CacheEntry rows and uses a sentinel to avoid importing repeatedly. The default options retain old files. An alternative WithV10FileNames keeps legacy files in place and transparently reads old rows. Migration performs a synchronous bridge and uses reflection, so run startup migration away from a UI dispatcher and do not claim Native AOT compatibility.

**Combination lesson:** After migrating a copied legacy store, use the matching Settings leaf to initialize observable preferences and the matching HttpDownloader leaf to refresh expired response entries. Keep legacy migration a startup concern and regular reads asynchronous.

**Source evidence:** [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.V10toV11/AkavacheBuilderExtensions.cs), [V10MigrationOptions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.V10toV11/V10MigrationOptions.cs). The project and shared build properties establish the lean contract.

## Akavache.V10toV11.Reactive

**Purpose:** Legacy v10 filename compatibility and migration into the current cache schema. This is the System.Reactive leaf; cache completion operations return IObservable<Unit> and scheduling accepts IScheduler. The namespace in this lesson is `Akavache.Reactive`.

**Setup:**

```powershell
dotnet add package Akavache.V10toV11.Reactive --version 13.0.0
dotnet add package Akavache.SystemTextJson.Reactive --version 13.0.0
dotnet add package Akavache.Sqlite3.Reactive --version 13.0.0
```

**Worked standalone lesson:**

```csharp
using Akavache.Reactive;
using Akavache.Reactive.SystemTextJson;
using Akavache.Reactive.Core;
using Akavache.Reactive.Sqlite3;
using Akavache.Reactive.V10toV11;

var builder = new AkavacheBuilder();
builder.WithApplicationName("AkavacheMigrationLesson");
builder.WithSerializerSystemTextJson();
builder.WithSqliteDefaults();
builder.MigrateFromV10();
var instance = builder.Build();
var cache = instance.LocalMachine
    ?? throw new InvalidOperationException("LocalMachine was not configured.");
Console.WriteLine((await Lesson.Run(cache.GetObject<Order>("order:42")))?.Status);
```

Prepare a disposable copy of a v10 application's cache directory with order:42 first; preserve its application name and original serializer contract. Configure the new caches before invoking MigrateFromV10. The source reads old CacheElement rows, writes current CacheEntry rows and uses a sentinel to avoid importing repeatedly. The default options retain old files. An alternative WithV10FileNames keeps legacy files in place and transparently reads old rows. Migration performs a synchronous bridge and uses reflection, so run startup migration away from a UI dispatcher and do not claim Native AOT compatibility.

**Combination lesson:** After migrating a copied legacy store, use the matching Settings leaf to initialize observable preferences and the matching HttpDownloader leaf to refresh expired response entries. Keep legacy migration a startup concern and regular reads asynchronous.

**Source evidence:** [AkavacheBuilderExtensions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.V10toV11/AkavacheBuilderExtensions.cs), [V10MigrationOptions.cs](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.V10toV11/V10MigrationOptions.cs). [Reactive project](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Akavache.V10toV11.Reactive/Akavache.V10toV11.Reactive.csproj) links the same implementation under REACTIVE_SHIM; [Directory.Build.props](https://github.com/reactiveui/Akavache/blob/879c4a8e1318c62c84f619e698f46f0e8a118290/src/Directory.Build.props) establishes the Unit/IScheduler aliases.


