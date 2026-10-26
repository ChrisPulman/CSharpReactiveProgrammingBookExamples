using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
using System.Windows.Controls;
namespace Book.Platforms;
public sealed class CounterView : ReactiveUI.Reactive.ReactiveUserControl<CounterViewModel>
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
    public static void Configure() => RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
}
