using ReactiveUI.Binding.Reactive;
using ReactiveUI.SourceGenerators;
using ReactiveObject = ReactiveUI.Reactive.ReactiveObject;

namespace BookListings.UI;

public partial class PumpViewModel : ReactiveObject, IDisposable
{
    [Reactive]
    public partial double PressureBar { get; set; }

    [Reactive]
    public partial bool IsRunning { get; set; }

    [ObservableAsProperty(ReadOnly = true)]
    public partial string StatusText { get; }

    public PumpViewModel()
    {
        _statusTextHelper = this.WhenAnyValue(
                vm => vm.IsRunning,
                vm => vm.PressureBar,
                (running, pressure) => running
                    ? $"Running at {pressure:F1} bar"
                    : "Stopped")
            .ToProperty(this, nameof(StatusText));
    }

    public void Dispose() => _statusTextHelper?.Dispose();
}

