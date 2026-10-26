using ReactiveUI;
using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;
namespace BookListings.BlazorExamples;

public sealed record SearchResult(string Title);
public interface ISearchService
{
    Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken);
}
public sealed class SearchService : ISearchService
{
    public Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<SearchResult>>([new(query.Trim())]);
    }
}
public sealed class SearchViewModel : ReactiveObject, IAsyncDisposable
{
    private readonly ISignalAsync<IReadOnlyList<SearchResult>> _searchResults = Signal.Create<IReadOnlyList<SearchResult>>();
    public IObservableAsync<IReadOnlyList<SearchResult>> SearchResults => _searchResults.Values;
    private string _query = string.Empty;
    private IReadOnlyList<SearchResult> _results = Array.Empty<SearchResult>();
    public string Query { get => _query; set => this.RaiseAndSetIfChanged(ref _query, value); }
    public IReadOnlyList<SearchResult> Results { get => _results; set => this.RaiseAndSetIfChanged(ref _results, value); }
    public ValueTask PublishResultsAsync(IReadOnlyList<SearchResult> results, CancellationToken cancellationToken)
        => _searchResults.OnNextAsync(results, cancellationToken);
    public ValueTask DisposeAsync() => _searchResults.DisposeAsync();
}
