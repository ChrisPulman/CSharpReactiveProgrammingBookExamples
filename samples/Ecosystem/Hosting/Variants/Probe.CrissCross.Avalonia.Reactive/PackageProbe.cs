using System;
using global::CrissCross.Reactive;
using ReactiveUI;
using Navigation = global::CrissCross.Reactive;
using Platform = global::CrissCross.Reactive.Avalonia;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static void ConfigureAndNavigate(
        Navigation.ISetNavigation navigationOwner,
        Platform.ViewModelRoutedViewHost host,
        Navigation.NavigationResolution resolution,
        string hostName = "book-main")
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentException.ThrowIfNullOrWhiteSpace(hostName);
        host.HostName = hostName;
        host.NavigateBackIsEnabled = true;
        navigationOwner.SetMainNavigationHost(host);
        host.Navigate(resolution);
    }

    public static IDisposable ComposeWithRegistry<TViewModel, TView>(
        Navigation.ISetNavigation navigationOwner,
        Platform.ViewModelRoutedViewHost host,
        IServiceProvider services,
        Func<IServiceProvider, TViewModel> createViewModel,
        Func<IServiceProvider, TView> createView,
        Action<Exception> onError,
        object? parameter = null)
        where TViewModel : class, Navigation.IRxObject
        where TView : class, IViewFor<TViewModel>
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(onError);
        var registry = new Navigation.NavigationRegistry();
        registry.Register(createViewModel, createView, "overview");
        var navigator = registry.CreateNavigator(services);
        return navigator.NavigateViewModel(typeof(TViewModel), new Navigation.NavigationRequestOptions
        {
            Contract = "overview",
            Parameter = parameter
        }).Subscribe(new HostObserver(navigationOwner, host, onError));
    }

    private sealed class HostObserver : IObserver<Navigation.NavigationResolution>
    {
        private readonly Platform.ViewModelRoutedViewHost _host;
        private readonly Action<Exception> _onError;
        private readonly Navigation.ISetNavigation _navigationOwner;

        public HostObserver(Navigation.ISetNavigation navigationOwner, Platform.ViewModelRoutedViewHost host, Action<Exception> onError)
        {
            _navigationOwner = navigationOwner;
            _host = host;
            _onError = onError;
        }

        public void OnNext(Navigation.NavigationResolution resolution) =>
            ConfigureAndNavigate(_navigationOwner, _host, resolution);

        public void OnError(Exception error) => _onError(error);

        public void OnCompleted() { }
    }
}


