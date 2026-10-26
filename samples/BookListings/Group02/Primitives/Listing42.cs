using ReactiveUI.Primitives.Signals;

public sealed record TemperatureSample(
    string DeviceId,
    double Celsius,
    DateTimeOffset Timestamp,
    bool GoodQuality);

public sealed class TemperatureFeed : IDisposable
{
    private readonly Signal<TemperatureSample> _samples = new();
    private bool _disposed;

    public IObservable<TemperatureSample> Samples => _samples;

    public void Publish(TemperatureSample sample)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _samples.OnNext(sample);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _samples.OnCompleted();
        _samples.Dispose();
    }
}
