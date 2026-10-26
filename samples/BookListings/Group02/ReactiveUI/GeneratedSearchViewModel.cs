using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;

using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;

namespace BookListings.ReactiveExamples;

public sealed partial class GeneratedSearchViewModel : ReactiveObject, IDisposable
{
    private readonly ISearchService _service;
    private readonly IScheduler _scheduler;
    private readonly IObservable<bool> _canSearch;
    private readonly IDisposable _errors;
    public GeneratedSearchViewModel(ISearchService service, IScheduler? scheduler = null)
    {
        _service = service;
        _scheduler = scheduler ?? RxSchedulers.MainThreadScheduler;
        _canSearch = this.WhenAnyValue(x => x.Query)
            .Select(static query => !string.IsNullOrWhiteSpace(query))
            .DistinctUntilChanged().ObserveOn(_scheduler);
        _errors = SearchCommand.ThrownExceptions.Subscribe(ex => LastError = ex.Message);
    }

    [Reactive] private string _query = string.Empty;
    public string? LastError { get; private set; }

    [ReactiveCommand(CanExecute = nameof(_canSearch), OutputScheduler = nameof(_scheduler))]
    private Task<IReadOnlyList<SearchResult>> SearchAsync(CancellationToken cancellationToken)
        => _service.SearchAsync(Query, cancellationToken);

    public void Dispose()
    {
        _errors.Dispose();
        SearchCommand.Dispose();
    }
}

