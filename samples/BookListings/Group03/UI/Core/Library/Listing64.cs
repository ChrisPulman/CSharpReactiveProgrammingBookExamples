using ReactiveUI.Primitives.Signals;
using System.Reactive.Linq;

namespace BookListings.UI;

// The internal signal has no Rx.NET dependency; this adapter owns the Rx boundary.
public sealed class PressureSource : IDisposable
{
    private readonly Signal<double> _pressure = new();
    public IObservable<double> ForUi() => Observable.Create<double>(observer => _pressure.Subscribe(observer));
    public void Publish(double value) => _pressure.OnNext(value);
    public void Dispose() => _pressure.Dispose();
}
public sealed class PressurePanel : IDisposable
{
    private readonly IDisposable _subscription;
    public double DisplayedPressure { get; private set; }
    public PressurePanel(PressureSource source) =>
        _subscription = source.ForUi().DistinctUntilChanged().Subscribe(value => DisplayedPressure = value);
    public void Dispose() => _subscription.Dispose();
}
