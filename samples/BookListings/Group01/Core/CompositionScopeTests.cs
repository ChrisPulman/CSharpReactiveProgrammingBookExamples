using System.Reactive.Linq;
using BookListings.Core;
using BookListings.Listing9;
using TUnit.Assertions;
using TUnit.Core;

namespace BookListings.Tests;

public class CompositionScopeTests
{
    [Test]
    public async Task Listing10_ResolverRemainsAliveUntilOwnerDisposes()
    {
        using var scope = Composition.RegisterAndResolve();
        await Assert.That(scope.ViewModel.HostScreen).IsTypeOf<ShellViewModel>();
        var shell = (ShellViewModel)scope.ViewModel.HostScreen;
        await Assert.That(ReferenceEquals(scope.First, scope.Resolve<ISensorGateway>())).IsTrue();
        await Assert.That(ReferenceEquals(scope.ViewModel, scope.Resolve<DeviceListViewModel>())).IsFalse();
        await shell.ShowDevices.Execute();
        await Assert.That(shell.Router.NavigationStack.Count).IsEqualTo(1);
        scope.Dispose();
        scope.Dispose();
        await Assert.That(shell.IsDisposed).IsTrue();
        await Assert.That(() => scope.Resolve<ISensorGateway>()).Throws<ObjectDisposedException>();
    }
}

public class ShellLifetimeTests
{
    [Test]
    public async Task Listing9_DisposalDetachesRoutingCommandState()
    {
        using var shell = new ShellViewModel();
        var changes = new List<bool>();
        using var state = shell.Router.NavigateBack.CanExecute.Subscribe(changes.Add);
        shell.Router.NavigationStack.Add(new DeviceListViewModel(shell));
        shell.Router.NavigationStack.Add(new DeviceListViewModel(shell));
        var beforeDispose = changes.Count;
        shell.Dispose();
        shell.Dispose();
        shell.Router.NavigationStack.Clear();
        await Assert.That(shell.IsDisposed).IsTrue();
        await Assert.That(changes.Last()).IsTrue();
        await Assert.That(changes.Count).IsEqualTo(beforeDispose);
    }
}
