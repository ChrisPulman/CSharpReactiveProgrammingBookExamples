using ReactiveUI.Reactive;
using System.Reactive;
namespace BookListings.Listing9;

public sealed class ShellViewModel : ReactiveObject, IScreen, IDisposable
{
    private readonly System.Reactive.Disposables.CompositeDisposable lifetime = new();
    public RoutingState Router { get; } = new();

    public ReactiveCommand<Unit, IRoutableViewModel> ShowDevices { get; }

    public ShellViewModel()
    {
        ShowDevices = ReactiveCommand.CreateFromObservable(
            () => Router.Navigate.Execute(new DeviceListViewModel(this)));
        lifetime.Add(ShowDevices);
        lifetime.Add(Router.Navigate);
        lifetime.Add(Router.NavigateBack);
        lifetime.Add(Router.NavigateAndReset);
    }

    public bool IsDisposed => lifetime.IsDisposed;
    public void Dispose() => lifetime.Dispose();
}

public sealed class DeviceListViewModel : ReactiveObject, IRoutableViewModel
{
    public string UrlPathSegment => "devices";
    public IScreen HostScreen { get; }

    public DeviceListViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen;
    }
}
