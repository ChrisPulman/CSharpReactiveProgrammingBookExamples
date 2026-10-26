using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Controls;
using ReactiveUI;
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
using ReactiveUI.Binding.Reactive;

namespace BookListings.Group01.Views;

public sealed class DeviceListViewModel : ReactiveObject, IDisposable
{
    private string filterText = string.Empty;
    private string selectedStatusText = "Ready";
    public string FilterText { get => filterText; set => this.RaiseAndSetIfChanged(ref filterText, value); }
    public string SelectedStatusText { get => selectedStatusText; set => this.RaiseAndSetIfChanged(ref selectedStatusText, value); }
    public ReactiveCommand<Unit, Unit> Refresh { get; }
    public DeviceListViewModel() => Refresh = ReactiveCommand.Create(() => { SelectedStatusText = $"Refreshed: {FilterText}"; });
    public void Dispose() => Refresh.Dispose();
}

// Listing 7. Code-only initialization keeps this sample independent of XAML.
public sealed class DeviceListView : ReactiveUserControl<DeviceListViewModel>
{
    public TextBox FilterTextBox { get; } = new();
    public TextBlock StatusText { get; } = new();
    public Button RefreshButton { get; } = new() { Content = "Refresh" };
    public DeviceListView()
    {
        InitializeComponent();
        this.WhenActivated(disposables =>
        {
            disposables.Add(this.Bind(ViewModel, vm => vm.FilterText, v => v.FilterTextBox.Text));
            disposables.Add(this.OneWayBind(ViewModel, vm => vm.SelectedStatusText, v => v.StatusText.Text));
            disposables.Add(this.BindCommand(ViewModel, vm => vm.Refresh, v => v.RefreshButton));
        });
    }
    private void InitializeComponent()
    {
        var panel = new StackPanel();
        panel.Children.Add(FilterTextBox);
        panel.Children.Add(StatusText);
        panel.Children.Add(RefreshButton);
        Content = panel;
    }
}

public sealed class DeviceEditorViewModel : ReactiveObject
{
    private string deviceName = string.Empty;
    public string DeviceName { get => deviceName; set => this.RaiseAndSetIfChanged(ref deviceName, value); }
}

// Listing 20. The released binding generator intercepts BindTwoWay at compile time.
public sealed class DeviceEditorView : ReactiveUserControl<DeviceEditorViewModel>
{
    public TextBox DeviceNameTextBox { get; } = new();
    public DeviceEditorView()
    {
        Content = DeviceNameTextBox;
        this.WhenActivated(disposables =>
            disposables.Add(ViewModel!.BindTwoWay(this, vm => vm.DeviceName, v => v.DeviceNameTextBox.Text)));
    }
}

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        _ = new Application();
        RxAppBuilder.CreateReactiveUIBuilder().WithWpf().WithMainThreadScheduler(System.Reactive.Concurrency.ImmediateScheduler.Instance).BuildApp();
        using var model = new DeviceListViewModel();
        var list = new DeviceListView { ViewModel = model };
        list.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        model.FilterText = "temperature";
        Console.WriteLine($"List model to view: {list.FilterTextBox.Text}");
        list.FilterTextBox.Text = "pressure";
        Console.WriteLine($"List view to model: {model.FilterText}");
        list.RefreshButton.Command.Execute(null);
        System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Console.WriteLine($"Command status: {list.StatusText.Text}");
        list.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
        model.FilterText = "inactive";
        Console.WriteLine($"After unload: {list.FilterTextBox.Text}");
        var editorModel = new DeviceEditorViewModel { DeviceName = "Sensor A" };
        var editor = new DeviceEditorView { ViewModel = editorModel };
        editor.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        Console.WriteLine($"Editor model to view: {editor.DeviceNameTextBox.Text}");
        editor.DeviceNameTextBox.Text = "Sensor B";
        Console.WriteLine($"Editor view to model: {editorModel.DeviceName}");
        editor.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
    }
}





