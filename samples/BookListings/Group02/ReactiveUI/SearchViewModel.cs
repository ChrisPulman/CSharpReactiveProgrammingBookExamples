using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;

using ReactiveUI.Reactive;

namespace BookListings.ReactiveExamples;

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

public sealed class SearchViewModel : ReactiveObject, IDisposable
{
    private readonly CompositeDisposable _lifetime = new();
    private readonly global::ReactiveUI.Binding.Reactive.ObservableAsPropertyHelper<IReadOnlyList<SearchResult>> _results;
    private readonly global::ReactiveUI.Binding.Reactive.ObservableAsPropertyHelper<bool> _isBusy;
    private string _query = string.Empty;
    private string? _error;

    public SearchViewModel(ISearchService service, IScheduler? scheduler = null)
    {
        scheduler ??= RxSchedulers.MainThreadScheduler;
        var canSearch = this.WhenAnyValue(x => x.Query)
            .Select(static query => !string.IsNullOrWhiteSpace(query))
            .DistinctUntilChanged().ObserveOn(scheduler);
        Search = ReactiveCommand.CreateFromTask(
            ct => service.SearchAsync(Query, ct), canSearch, outputScheduler: scheduler);
        _results = Search.ToProperty(this, nameof(Results), Array.Empty<SearchResult>(), scheduler: scheduler);
        _isBusy = Search.IsExecuting.ToProperty(this, nameof(IsBusy), scheduler: scheduler);
        _lifetime.Add(Search.ThrownExceptions.Subscribe(ex => Error = ex.Message));
        _lifetime.Add(_results);
        _lifetime.Add(_isBusy);
        _lifetime.Add(Search);
    }

    public ReactiveCommand<Unit, IReadOnlyList<SearchResult>> Search { get; }
    public IReadOnlyList<SearchResult> Results => _results.Value;
    public bool IsBusy => _isBusy.Value;
    public string? Error { get => _error; private set => this.RaiseAndSetIfChanged(ref _error, value); }
    public string Query { get => _query; set => this.RaiseAndSetIfChanged(ref _query, value); }
    public void Dispose() => _lifetime.Dispose();
}


