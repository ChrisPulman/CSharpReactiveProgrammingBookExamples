using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
using System.Windows.Forms;
namespace Book.Platforms;
public sealed class CounterView : ReactiveUI.Reactive.Winforms.ReactiveUserControl<CounterViewModel>
{
    public Label CountLabel { get; } = new();
    public Button IncrementButton { get; } = new() { Text = "Increment" };
    public CounterView()
    {
        Controls.Add(CountLabel); Controls.Add(IncrementButton); IncrementButton.Top = 40;
        ViewModel = new CounterViewModel();
        this.WhenActivated(disposables =>
        {
            disposables.Add(this.OneWayBind(ViewModel, vm => vm.Count, v => v.CountLabel.Text, count => count.ToString()));
            disposables.Add(this.BindCommand(ViewModel, vm => vm.Increment, v => v.IncrementButton));
        });
    }
    public static void Configure() => RxAppBuilder.CreateReactiveUIBuilder().WithWinForms().BuildApp();
}
