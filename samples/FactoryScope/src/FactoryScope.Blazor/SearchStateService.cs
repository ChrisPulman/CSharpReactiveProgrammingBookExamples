using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;

namespace FactoryScope.Blazor;

public sealed class SearchStateService : IAsyncDisposable
{
    private readonly ISignalAsync<SearchState> stateSubject =
        Signal.CreateBehavior(SearchState.Empty);

    public IObservableAsync<SearchState> States => stateSubject.Values;

    public async ValueTask SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        await stateSubject.OnNextAsync(
            SearchState.Empty with { Query = query, IsLoading = true, Status = "Searching..." },
            cancellationToken);

        await Task.Delay(250, cancellationToken);

        var results = new[]
        {
            $"{query} result 1",
            $"{query} result 2",
            $"{query} result 3"
        };

        await stateSubject.OnNextAsync(
            new SearchState(query, false, "Complete", results),
            cancellationToken);
    }

    public ValueTask DisposeAsync() => stateSubject.DisposeAsync();
}

