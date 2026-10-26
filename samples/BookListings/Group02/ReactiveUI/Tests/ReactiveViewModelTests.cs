using System.Reactive.Concurrency;
using System.Reactive.Linq;
using BookListings.ReactiveExamples;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;

namespace BookListings.ReactiveExamples.Tests;

public sealed class SearchViewModelTests
{
    [Test]
    public async Task Search_ValidQuery_PublishesResults()
    {
        using var vm = new SearchViewModel(new SearchService(), ImmediateScheduler.Instance);
        await Assert.That(await vm.Search.CanExecute.FirstAsync()).IsFalse();
        vm.Query = "  pump  ";
        await Assert.That(await vm.Search.CanExecute.FirstAsync()).IsTrue();
        var result = await vm.Search.Execute();
        await Assert.That(result[0].Title).IsEqualTo("pump");
        await Assert.That(vm.Results[0].Title).IsEqualTo("pump");
        await Assert.That(vm.IsBusy).IsFalse();
        await Assert.That(vm.Error).IsNull();
    }
    [Test]
    public async Task Search_Failure_ReportsErrorAndCanRetry()
    {
        using var vm = new SearchViewModel(new FailingSearchService(), ImmediateScheduler.Instance) { Query = "pump" };
        await Assert.That(async () => await vm.Search.Execute()).Throws<InvalidOperationException>();
        await Assert.That(vm.Error).IsEqualTo("Offline");
        await Assert.That(vm.IsBusy).IsFalse();
        await Assert.That(await vm.Search.CanExecute.FirstAsync()).IsTrue();
    }
    private sealed class FailingSearchService : ISearchService
    {
        public Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken)
            => Task.FromException<IReadOnlyList<SearchResult>>(new InvalidOperationException("Offline"));
    }
}
public sealed class GeneratedSearchViewModelTests
{
    [Test]
    public async Task GeneratedCommand_ValidQuery_UsesGeneratedProperty()
    {
        using var vm = new GeneratedSearchViewModel(new SearchService(), ImmediateScheduler.Instance);
        await Assert.That(await vm.SearchCommand.CanExecute.FirstAsync()).IsFalse();
        vm.Query = "valve";
        var result = await vm.SearchCommand.Execute();
        await Assert.That(result[0].Title).IsEqualTo("valve");
        await Assert.That(vm.LastError).IsNull();
    }
}
public sealed class BindingExampleTests
{
    [Test]
    public async Task Binding_NameAndNestedCity_FollowsUpdatesAndDisposes()
    {
        var vm = new PersonViewModel { Name = "Chris", Address = new Address { City = "London" } };
        var view = new PersonView();
        var names = new List<string>();
        var cities = new List<string>();
        using var nameSubscription = BindingExample.ObserveName(vm).Subscribe(names.Add);
        using var citySubscription = BindingExample.ObserveCity(vm).Subscribe(cities.Add);
        using var binding = BindingExample.BindName(vm, view, ImmediateScheduler.Instance);
        await Assert.That(view.NameLabel.Text).IsEqualTo("Chris");
        vm.Name = "Pat";
        vm.Address.City = "York";
        vm.Address = new Address { City = "Bath" };
        await Assert.That(names.Last()).IsEqualTo("Pat");
        await Assert.That(cities.Last()).IsEqualTo("Bath");
        await Assert.That(view.NameLabel.Text).IsEqualTo("Pat");
        binding.Dispose();
        vm.Name = "Alex";
        await Assert.That(view.NameLabel.Text).IsEqualTo("Pat");
    }
}
public sealed class DevicesViewModelTests
{
    [Test]
    public async Task Snapshot_FiltersSortsReplacesAndDisposesRows()
    {
        using var vm = new DevicesViewModel(ImmediateScheduler.Instance);
        vm.ApplySnapshot([new("2", "Valve", true), new("1", "Pump", true), new("3", "Hidden", false)]);
        await Assert.That(vm.Rows.Count).IsEqualTo(2);
        await Assert.That(vm.Rows[0].Name).IsEqualTo("Pump");
        var replaced = vm.Rows[0];
        vm.Upsert(new("1", "Motor", true));
        await Assert.That(replaced.IsDisposed).IsTrue();
        await Assert.That(vm.Rows[0].Name).IsEqualTo("Motor");
        var removed = vm.Rows[0];
        vm.ApplySnapshot([new("4", "Conveyor", true)]);
        await Assert.That(removed.IsDisposed).IsTrue();
        await Assert.That(vm.Rows.Count).IsEqualTo(1);
        await Assert.That(vm.Rows[0].Id).IsEqualTo("4");
        var remaining = vm.Rows[0];
        vm.Dispose();
        await Assert.That(remaining.IsDisposed).IsTrue();
    }
}
