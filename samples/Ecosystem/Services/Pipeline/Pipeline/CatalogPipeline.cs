using System.Net;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Reactive.Threading.Tasks;
using Akavache.Reactive;
using Refit;

namespace Services.Pipeline;

public enum LoadStatus { Idle, Loading, Network, Cached, Failed, Cancelled }
public sealed record CatalogState(LoadStatus Status, CatalogItem? Item = null);

/// <summary>Loads a validated item, falling back to an unexpired cache entry on transport failure.</summary>
public sealed class CatalogPipeline(ICatalogApi api, IBlobCache cache, Func<DateTimeOffset> now) : IDisposable
{
    private readonly BehaviorSubject<CatalogState> _state = new(new(LoadStatus.Idle));
    public IObservable<CatalogState> State => _state.AsObservable();

    // The caller serializes refreshes and owns the injected HTTP client and cache.
    public async Task<CatalogItem> RefreshAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        cancellationToken.ThrowIfCancellationRequested();
        _state.OnNext(new(LoadStatus.Loading));
        try
        {
            CatalogItem item;
            try
            {
                item = await api.GetAsync(id, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception error) when (error is HttpRequestException || error is ApiRequestException { InnerException: HttpRequestException } || error is ApiException { StatusCode: HttpStatusCode.ServiceUnavailable })
            {
                CatalogItem? cached;
                try
                {
                    cached = await cache.GetObject<CatalogItem>(Key(id)).ObserveOn(TaskPoolScheduler.Default).ToTask(cancellationToken).ConfigureAwait(false);
                }
                catch (KeyNotFoundException)
                {
                    throw new HttpRequestException("The service is unavailable and no unexpired cache entry exists.", error);
                }
                if (cached is null)
                {
                    throw new InvalidDataException("The cached item is null.");
                }
                Validate(cached, id);
                _state.OnNext(new(LoadStatus.Cached, cached));
                return cached;
            }
            Validate(item, id);
            // SQLite emits on its dedicated worker. Resume on a pool thread so an owner can dispose safely.
            await cache.InsertObject(Key(id), item, now().AddMinutes(5)).ObserveOn(TaskPoolScheduler.Default).ToTask(cancellationToken).ConfigureAwait(false);
            _state.OnNext(new(LoadStatus.Network, item));
            return item;
        }
        catch (OperationCanceledException)
        {
            _state.OnNext(new(LoadStatus.Cancelled));
            throw;
        }
        catch
        {
            _state.OnNext(new(LoadStatus.Failed));
            throw;
        }
    }

    public static string Key(int id) => $"catalog:v1:item:{id}";
    private static void Validate(CatalogItem item, int id)
    {
        if (item.Id != id || string.IsNullOrWhiteSpace(item.Name))
        {
            throw new InvalidDataException("The response does not contain the requested valid item.");
        }
    }
    public void Dispose() => _state.Dispose();
}
