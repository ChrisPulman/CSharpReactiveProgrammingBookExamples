using Microsoft.Reactive.Testing;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.Group04.Search;

public sealed class SearchViewModelTests
{
    [Test]
    public async Task Listing099_ActivationOwnsDebouncedSearch()
    {
        var clock = new TestScheduler();
        var api = new SearchApi();
        using var vm = new SearchViewModel(api, ImmediateScheduler.Instance, clock);
        using var errors = vm.Search.ThrownExceptions.Subscribe(error => throw error);
        bool canExecute = true;
        using var availability = vm.Search.CanExecute.Subscribe(value => canExecute = value);
        await Assert.That(canExecute).IsFalse();

        using (vm.Activator.Activate())
        {
            vm.Query = "pump";
            await Assert.That(canExecute).IsTrue();
            clock.AdvanceBy(TimeSpan.FromMilliseconds(399).Ticks);
            await Assert.That(api.Calls.Count).IsEqualTo(0);
            clock.AdvanceBy(TimeSpan.FromMilliseconds(1).Ticks);
            await Assert.That(api.Calls.Count).IsEqualTo(1);
            await Assert.That(api.Calls[0]).IsEqualTo("pump");
        }

        vm.Query = "inactive";
        clock.AdvanceBy(TimeSpan.FromSeconds(1).Ticks);
        await Assert.That(api.Calls.Count).IsEqualTo(1);
    }

    private sealed class SearchApi : ISearchApi
    {
        public List<string> Calls { get; } = [];

        public Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls.Add(query);
            return Task.FromResult<IReadOnlyList<SearchResult>>([new(query)]);
        }
    }
}
