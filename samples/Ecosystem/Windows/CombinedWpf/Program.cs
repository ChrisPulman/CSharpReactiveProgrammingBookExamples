using System.Windows;
using System.Windows.Controls;
using ReactiveUI;
using ReactiveUI.Primitives.Reactive;
using CP.AnimationRx.Reactive;
using CP.ReactiveUI.Primitives.Windows.Reactive.Desktop.SystemMonitoring;

namespace Book.Windows.CombinedWpf;
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        var status = new TextBlock { Text = "Click to capture physical memory", Margin = new Thickness(16), Opacity = 0.2 };
        var read = ReactiveCommand.Create(
            () => MemoryMonitoring.Capture().UsedPhysicalBytes,
            outputScheduler: new ReactiveUI.Primitives.Concurrency.DispatcherSequencer(app.Dispatcher));
        var button = new Button { Content = "Capture memory", Command = read, Margin = new Thickness(16) };
        var panel = new StackPanel(); panel.Children.Add(button); panel.Children.Add(status);
        var window = new Window { Title = "Reactive memory card", Content = panel, Width = 460, Height = 180 };
        IDisposable? fade = null;
        var output = read.Subscribe(bytes => window.Dispatcher.Invoke(() =>
        {
            status.Text = $"Used physical bytes: {bytes:N0}";
            fade?.Dispose();
            status.Opacity = 0.2;
            fade = status.OpacityTo(300, 1.0, Ease.SineInOut).Subscribe();
        }));
        var errors = read.ThrownExceptions.Subscribe(error => window.Dispatcher.Invoke(() => status.Text = error.Message));
        window.Closed += (_, _) => { fade?.Dispose(); output.Dispose(); errors.Dispose(); read.Dispose(); };
        app.Run(window);
    }
}
