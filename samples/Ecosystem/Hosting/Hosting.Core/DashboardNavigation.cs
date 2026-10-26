using CrissCross;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Extensions;

namespace Hosting.Core;

public sealed class DashboardViewModel : RxObject
{
    public string Title => "Tank dashboard";
}

public sealed class DashboardView : IViewFor<DashboardViewModel>
{
    public DashboardViewModel? ViewModel { get; set; }
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (DashboardViewModel?)value;
    }
}

/// <summary>Resolves a view/model pair without requiring a platform UI loop.</summary>
public static class DashboardNavigation
{
    public static NavigationRegistry CreateRegistry()
    {
        var registry = new NavigationRegistry();
        registry.Register(static _ => new DashboardViewModel(), static _ => new DashboardView(), "Tank");
        return registry;
    }
    public static async Task<NavigationResolution<DashboardViewModel, DashboardView>> ResolveAsync(string contract) =>
        await CreateRegistry().CreateNavigator().NavigateViewModel(
            new ViewModelNavigationRequest<DashboardViewModel, DashboardView>
            {
                Options = new NavigationRequestOptions { Contract = contract }
            }).FirstAsync();
}
