using Hosting.Core;
using CrissCross;
using ReactiveUI.Binding;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;

public sealed class DashboardNavigationTests
{
    /// <summary>Checks that the nongeneric view contract exposes its current model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewContract_ExposesAssignedModel()
    {
        var model = new DashboardViewModel();
        IViewFor view = new DashboardView { ViewModel = model };
        await Assert.That(ReferenceEquals(view.ViewModel, model)).IsTrue();
    }
    /// <summary>Checks that registry factories assign the resolved model to its view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_KnownContract_AssignsViewModel()
    {
        var result = await DashboardNavigation.ResolveAsync("Tank");
        await Assert.That(ReferenceEquals(result.ViewModel, result.View.ViewModel)).IsTrue();
        await Assert.That(result.ViewModel.Title).IsEqualTo("Tank dashboard");
    }
    /// <summary>Checks that unknown contracts fail instead of resolving an unrelated dashboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_UnknownContract_FailsExplicitly() =>
        await Assert.That(async () => await DashboardNavigation.ResolveAsync("Missing")).Throws<NavigationResolutionException>();

    /// <summary>Checks that duplicate registration is rejected during composition.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_DuplicateContract_FailsExplicitly()
    {
        var registry = DashboardNavigation.CreateRegistry();
        await Assert.That(() => registry.Register(
            static _ => new DashboardViewModel(), static _ => new DashboardView(), "Tank"))
            .Throws<NavigationRegistrationException>();
    }
}
