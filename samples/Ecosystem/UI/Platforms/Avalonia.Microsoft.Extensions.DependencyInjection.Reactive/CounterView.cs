using Avalonia;
using Avalonia.Controls;
using ReactiveUI.Reactive;
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Avalonia.Reactive.Splat;
using Microsoft.Extensions.DependencyInjection;
namespace Book.Platforms;
public sealed class App : Application { }
public static class Startup
{
    public static AppBuilder Configure() => AppBuilder.Configure<App>().UseReactiveUIWithMicrosoftDependencyResolver(services => services.AddTransient<CounterViewModel>());
}
public sealed class CounterView : ReactiveUserControl<CounterViewModel>
{
    public TextBlock CountLabel { get; } = new();
    public Button IncrementButton { get; } = new() { Content = "Increment" };
    public CounterView()
    {
        Content = new StackPanel { Children = { CountLabel, IncrementButton } };
        ViewModel = new CounterViewModel();
        this.WhenActivated(disposables =>
        {
            disposables.Add(this.OneWayBind(ViewModel, vm => vm.Count, v => v.CountLabel.Text, count => count.ToString()));
            disposables.Add(this.BindCommand(ViewModel, vm => vm.Increment, v => v.IncrementButton));
        });
    }
}
