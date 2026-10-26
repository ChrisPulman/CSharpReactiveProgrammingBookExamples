using CrissCross.Reactive.WPF;
using CrissCross.Reactive;
using ReactiveUI.Reactive.Builder;
using Splat;
using System.Reactive.Linq;
using System.Windows.Threading;
using TUnit.Assertions;
using TUnit.Core;

namespace BookListings.Group03.Platforms;

public sealed class NavigationTests
{
    [Test]
    public async Task Listing59_CrissCross_command_navigates_host()
    {
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var dispatcher = Dispatcher.CurrentDispatcher;
                RxAppBuilder.CreateReactiveUIBuilder().WithWpf()
                    .WithMainThreadScheduler(System.Reactive.Concurrency.ImmediateScheduler.Instance)
                    .WithViewsFromAssembly(typeof(ShellViewModel).Assembly).BuildApp();
                ReactiveUI.Reactive.RxSchedulers.MainThreadScheduler = System.Reactive.Concurrency.ImmediateScheduler.Instance;
                AppLocator.CurrentMutable.RegisterConstant(new AlarmListViewModel());
                AppLocator.CurrentMutable.Register(() => new AlarmListView(), typeof(ReactiveUI.Binding.Reactive.IViewFor<AlarmListViewModel>));
                using var host = new ViewModelRoutedViewHost { Name = "mainWindow", HostName = "mainWindow" };
                using var shell = new ShellViewModel();
                shell.SetMainNavigationHost(host);
                host.Setup();
                bool navigated = false;
                var frame = new DispatcherFrame();
                using var observed = host.CurrentViewModel.Subscribe(vm =>
                {
                    navigated = vm is AlarmListViewModel;
                    if (navigated) frame.Continue = false;
                });
                var timeout = new DispatcherTimer(TimeSpan.FromSeconds(5), DispatcherPriority.Background,
                    (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
                timeout.Start();
                using var execution = shell.OpenAlarms.Execute().Subscribe();
                if (!navigated) Dispatcher.PushFrame(frame);
                timeout.Stop();
                completion.SetResult(navigated && host.Content is AlarmListView);
            }
            catch (Exception error) { completion.SetException(error); }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await Assert.That(await completion.Task).IsTrue();
    }
}
