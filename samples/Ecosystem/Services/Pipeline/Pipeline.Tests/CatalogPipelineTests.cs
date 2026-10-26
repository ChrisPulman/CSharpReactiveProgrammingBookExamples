using System.Net;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using Akavache.Reactive;
using Akavache.Reactive.Sqlite3;
using Akavache.Reactive.SystemTextJson;
using Refit;
using Services.Pipeline;

namespace Services.Pipeline.Tests;

public sealed class CatalogPipelineTests
{
    /// <summary>Verifies the executable demonstration prints the ordered online and offline state transitions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Demo_OnlineThenOffline_PrintsStates()
    {
        using var output = new StringWriter();
        await DemoScript.RunAsync(output);
        await Assert.That(output.ToString()).IsEqualTo(string.Join(Environment.NewLine, "Idle: ", "Loading: ", "Network: Reactive Programming", "Loading: ", "Cached: Reactive Programming", ""));
    }

    /// <summary>Verifies the generated route, typed response, cache write, and reactive state sequence.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_Online_PublishesAndCachesTypedItem()
    {
        using var fixture = new Fixture();
        var item = await fixture.Pipeline.RefreshAsync(1);
        var cached = await fixture.Cache.GetObject<CatalogItem>(CatalogPipeline.Key(1)).ToTask();
        await Assert.That(item).IsEqualTo(new CatalogItem(1, "Reactive Programming"));
        await Assert.That(cached).IsEqualTo(item);
        await Assert.That(fixture.Handler.LastPath).IsEqualTo("/items/1");
        await Assert.That(fixture.States.Select(state => state.Status).SequenceEqual(new[] { LoadStatus.Idle, LoadStatus.Loading, LoadStatus.Network })).IsTrue();
    }

    /// <summary>Verifies transport and HTTP 503 failures use a valid cached item.</summary>
    /// <param name="offline">Whether the fake transport throws instead of returning HTTP 503.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test, Arguments(true), Arguments(false)]
    public async Task Refresh_Unavailable_ReturnsCachedItem(bool offline)
    {
        using var fixture = new Fixture();
        var first = await fixture.Pipeline.RefreshAsync(1);
        fixture.Handler.Offline = offline;
        fixture.Handler.StatusCode = HttpStatusCode.ServiceUnavailable;
        var second = await fixture.Pipeline.RefreshAsync(1);
        await Assert.That(second).IsEqualTo(first);
        await Assert.That(fixture.States.Last().Status).IsEqualTo(LoadStatus.Cached);
        await Assert.That(fixture.Handler.Requests).IsEqualTo(2);
    }

    /// <summary>Verifies expired entries are rejected without sleeping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_ExpiredCache_FailsOffline()
    {
        using var fixture = new Fixture();
        await fixture.Pipeline.RefreshAsync(1);
        fixture.Clock.Now = fixture.Clock.Now.AddMinutes(6);
        fixture.Handler.Offline = true;
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<HttpRequestException>();
        await Assert.That(fixture.States.Last().Status).IsEqualTo(LoadStatus.Failed);
    }

    /// <summary>Verifies a cache miss cannot turn an offline request into a success.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_MissingCache_FailsOffline()
    {
        using var fixture = new Fixture();
        fixture.Handler.Offline = true;
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<HttpRequestException>();
    }

    /// <summary>Verifies HTTP 404 propagates even if an older response exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_NotFound_DoesNotFallback()
    {
        using var fixture = new Fixture();
        await fixture.Pipeline.RefreshAsync(1);
        fixture.Handler.StatusCode = HttpStatusCode.NotFound;
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<ApiException>();
        await Assert.That(fixture.States.Last().Status).IsEqualTo(LoadStatus.Failed);
    }

    /// <summary>Verifies invalid identifiers never reach HTTP or change state.</summary>
    /// <param name="id">An invalid identifier.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test, Arguments(0), Arguments(-1)]
    public async Task Refresh_InvalidId_RejectsBeforeHttp(int id)
    {
        using var fixture = new Fixture();
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(id); }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(fixture.Handler.Requests).IsEqualTo(0);
        await Assert.That(fixture.States.Count).IsEqualTo(1);
    }

    /// <summary>Verifies cancellation is propagated before any request or cache lookup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_CancelledBeforeStart_Propagates()
    {
        using var fixture = new Fixture();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1, cancellation.Token); }).Throws<OperationCanceledException>();
        await Assert.That(fixture.Handler.Requests).IsEqualTo(0);
    }

    /// <summary>Verifies cancellation during an awaited API call publishes cancellation and preserves the cache.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_CancelledDuringApi_PublishesCancelled()
    {
        using var fixture = new Fixture();
        var original = new CatalogItem(1, "Original");
        await fixture.Cache.InsertObject(CatalogPipeline.Key(1), original).ToTask();
        using var cancellation = new CancellationTokenSource();
        var api = new ScriptedApi(() =>
        {
            cancellation.Cancel();
            return Task.FromCanceled<CatalogItem>(cancellation.Token);
        });
        using var pipeline = new CatalogPipeline(api, fixture.Cache, () => fixture.Clock.Now);
        var states = new List<CatalogState>();
        using var subscription = pipeline.State.Subscribe(states.Add);
        await Assert.That(async () => { await pipeline.RefreshAsync(1, cancellation.Token); }).Throws<TaskCanceledException>();
        await Assert.That(states.Last().Status).IsEqualTo(LoadStatus.Cancelled);
        await Assert.That(await fixture.Cache.GetObject<CatalogItem>(CatalogPipeline.Key(1)).ToTask()).IsEqualTo(original);
    }

    /// <summary>Verifies corrupt cached data cannot become a successful fallback.</summary>
    /// <param name="nullValue">Whether to store a null item rather than a mismatched identifier.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test, Arguments(true), Arguments(false)]
    public async Task Refresh_InvalidCachedItem_RejectsFallback(bool nullValue)
    {
        using var fixture = new Fixture();
        await fixture.Cache.InsertObject<CatalogItem?>(CatalogPipeline.Key(1), nullValue ? null : new CatalogItem(2, "Wrong")).ToTask();
        fixture.Handler.Offline = true;
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<InvalidDataException>();
        await Assert.That(fixture.States.Last().Status).IsEqualTo(LoadStatus.Failed);
    }

    /// <summary>Verifies a direct transport failure can fall back without depending on Refit's exception wrapper.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_DirectTransportFailure_ReturnsCachedItem()
    {
        using var fixture = new Fixture();
        var original = new CatalogItem(1, "Original");
        await fixture.Cache.InsertObject(CatalogPipeline.Key(1), original).ToTask();
        using var pipeline = new CatalogPipeline(new ScriptedApi(() => Task.FromException<CatalogItem>(new HttpRequestException("Offline"))), fixture.Cache, () => fixture.Clock.Now);
        await Assert.That(await pipeline.RefreshAsync(1)).IsEqualTo(original);
    }

    /// <summary>Verifies invalid response data is not cached.</summary>
    /// <param name="json">A syntactically valid but semantically invalid response.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test, Arguments("{\"id\":2,\"name\":\"Other\"}"), Arguments("{\"id\":1,\"name\":\" \"}")]
    public async Task Refresh_InvalidResponse_DoesNotCache(string json)
    {
        using var fixture = new Fixture();
        fixture.Handler.Json = json;
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<InvalidDataException>();
        await Assert.That(() => fixture.Cache.GetObject<CatalogItem>(CatalogPipeline.Key(1)).ToTask()).Throws<KeyNotFoundException>();
    }

    /// <summary>Verifies invalid new data cannot overwrite an existing valid cached item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_InvalidResponse_PreservesPreviousCache()
    {
        using var fixture = new Fixture();
        var original = await fixture.Pipeline.RefreshAsync(1);
        fixture.Handler.Json = "{\"id\":2,\"name\":\"Wrong\"}";
        await Assert.That(async () => { await fixture.Pipeline.RefreshAsync(1); }).Throws<InvalidDataException>();
        await Assert.That(await fixture.Cache.GetObject<CatalogItem>(CatalogPipeline.Key(1)).ToTask()).IsEqualTo(original);
    }

    /// <summary>Verifies independently composed resolvers keep different service and cache instances.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Composition_IndependentResolvers_DoNotShareRegistrations()
    {
        using var first = new Fixture();
        using var second = new Fixture();
        await first.Pipeline.RefreshAsync(1);
        second.Handler.Offline = true;
        await Assert.That(async () => { await second.Pipeline.RefreshAsync(1); }).Throws<HttpRequestException>();
        await Assert.That(first.Resolver.GetService<IBlobCache>()).IsSameReferenceAs(first.Cache);
        await Assert.That(second.Resolver.GetService<IBlobCache>()).IsSameReferenceAs(second.Cache);
    }

    /// <summary>Verifies SQLite retains an item after its cache instance is disposed and reopened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cache_Sqlite_ReopensStoredItem()
    {
        SQLitePCL.Batteries_V2.Init();
        var directory = Path.Combine(Path.GetTempPath(), $"services-pipeline-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "catalog.db");
        try
        {
            using (var cache = new SqliteBlobCache(path, new SystemJsonSerializer()))
            {
                await cache.InsertObject("item", new CatalogItem(1, "Stored")).ToTask();
                await cache.Flush().ObserveOn(TaskPoolScheduler.Default).ToTask();
            }
            using var reopened = new SqliteBlobCache(path, new SystemJsonSerializer());
            await Assert.That(await reopened.GetObject<CatalogItem>("item").ObserveOn(TaskPoolScheduler.Default).ToTask()).IsEqualTo(new CatalogItem(1, "Stored"));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>Verifies the composition owner disposes the fake HTTP handler.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fixture_Dispose_ReleasesHttpHandler()
    {
        var fixture = new Fixture();
        fixture.Dispose();
        await Assert.That(fixture.Handler.WasDisposed).IsTrue();
    }

    private sealed class Fixture : IDisposable
    {
        private readonly HttpClient _http;
        private readonly IDisposable _subscription;
        public DemoHttpHandler Handler { get; } = new();
        public ManualClockScheduler Clock { get; } = new();
        public InMemoryBlobCache Cache { get; }
        public Splat.InstanceGenericFirstDependencyResolver Resolver { get; }
        public CatalogPipeline Pipeline { get; }
        public List<CatalogState> States { get; } = [];

        public Fixture()
        {
            _http = new HttpClient(Handler) { BaseAddress = new Uri("https://catalog.example.test") };
            Cache = new InMemoryBlobCache(Clock, new SystemJsonSerializer());
            Resolver = Composition.Create(_http, Cache, () => Clock.Now);
            Pipeline = Resolver.GetService<CatalogPipeline>() ?? throw new InvalidOperationException("Pipeline not registered.");
            _subscription = Pipeline.State.Subscribe(States.Add);
        }
        public void Dispose()
        {
            _subscription.Dispose();
            Pipeline.Dispose();
            Resolver.Dispose();
            Cache.Dispose();
            _http.Dispose();
        }
    }

    private sealed class ScriptedApi(Func<Task<CatalogItem>> send) : ICatalogApi
    {
        public Task<CatalogItem> GetAsync(int id, CancellationToken cancellationToken) => send();
    }

    // Akavache reads this scheduler's Now for expiry; operations execute immediately.
    private sealed class ManualClockScheduler : IScheduler
    {
        public DateTimeOffset Now { get; set; } = new(2030, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public IDisposable Schedule<TState>(TState state, Func<IScheduler, TState, IDisposable> action) => action(this, state);
        public IDisposable Schedule<TState>(TState state, TimeSpan dueTime, Func<IScheduler, TState, IDisposable> action) => throw new NotSupportedException("This fixture has no timers.");
        public IDisposable Schedule<TState>(TState state, DateTimeOffset dueTime, Func<IScheduler, TState, IDisposable> action) => throw new NotSupportedException("This fixture has no timers.");
    }
}


