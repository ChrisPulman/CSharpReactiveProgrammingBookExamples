using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace BookListings.Group04.Search;

public sealed record SearchResult(string Title);

public interface ISearchApi
{
    Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken);
}

public partial class SearchViewModel : ReactiveObject, IActivatableViewModel, IDisposable
{
    public ViewModelActivator Activator { get; } = new();

    [Reactive]
    public partial string Query { get; set; } = "";

    public ReactiveCommand<Unit, IReadOnlyList<SearchResult>> Search { get; }

    public SearchViewModel(ISearchApi api, IScheduler mainThread, IScheduler taskPool)
    {
        ArgumentNullException.ThrowIfNull(api);
        IObservable<bool> canSearch = this.WhenAnyValue(vm => vm.Query)
            .Select(static query => !string.IsNullOrWhiteSpace(query))
            .ObserveOn(mainThread);

        Search = ReactiveCommand.CreateFromTask(
            ct => api.SearchAsync(Query, ct), canSearch, outputScheduler: mainThread);

        this.WhenActivated(disposables =>
        {
            disposables.Add(this.WhenAnyValue(vm => vm.Query)
                .Throttle(TimeSpan.FromMilliseconds(400), taskPool)
                .Select(static _ => Unit.Default)
                .InvokeCommand(Search));
        });
    }

    public void Dispose()
    {
        Activator.Dispose();
        Search.Dispose();
    }
}
