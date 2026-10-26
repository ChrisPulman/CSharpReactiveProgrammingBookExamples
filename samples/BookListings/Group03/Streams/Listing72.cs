using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;
using System.Reactive.Linq;

namespace BookListings.Streams;

public sealed partial class PumpState : ReactiveObject
{
    [Reactive]
    public partial double PressureBar { get; set; }

    public IDisposable Connect(IObservable<PressureReading> pressure) =>
        pressure.Subscribe(reading => PressureBar = reading.Bar);
}

