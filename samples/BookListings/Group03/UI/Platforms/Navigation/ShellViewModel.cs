using CrissCross.Reactive;
using ReactiveUI.Reactive;
using System.Reactive;

namespace BookListings.Group03.Platforms;

public sealed class AlarmListViewModel : RxObject;

public sealed class AlarmListView : ReactiveUserControl<AlarmListViewModel>;

public sealed class ShellViewModel : RxObject, IUseHostedNavigation, ISetNavigation
{
    public ReactiveCommand<Unit, Unit> OpenAlarms { get; }

    public ShellViewModel()
    {
        OpenAlarms = ReactiveCommand.Create(() =>
            this.NavigateToView(typeof(AlarmListViewModel),
                new NavigationRequestOptions { HostName = "mainWindow" }));
        Disposables.Add(OpenAlarms);
    }
}
