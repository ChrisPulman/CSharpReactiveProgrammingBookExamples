using System;
using ReactiveUI;
using Navigation = global::CrissCross.Reactive;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static IDisposable RegisterAndNavigate<TViewModel, TView>(
        IServiceProvider services,
        Func<IServiceProvider, TViewModel> createViewModel,
        Func<IServiceProvider, TView> createView,
        IObserver<Navigation.NavigationResolution<TViewModel, TView>> observer,
        object? parameter = null)
        where TViewModel : class, Navigation.IRxObject
        where TView : class, IViewFor<TViewModel>
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(observer);
        var registry = new Navigation.NavigationRegistry();
        registry.Register(createViewModel, createView, "overview");
        var navigator = registry.CreateNavigator(services);
        return navigator.NavigateViewModel(new Navigation.ViewModelNavigationRequest<TViewModel, TView>
        {
            Options = new Navigation.NavigationRequestOptions
            {
                Contract = "overview",
                Parameter = parameter
            }
        }).Subscribe(observer);
    }
}

