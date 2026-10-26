using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public sealed class TemperatureBus : IDisposable
{
    private readonly Signal<double> _rawCelsius = new();
    private readonly IDisposable _subscription;

    public TemperatureBus(Action<double> publishFahrenheit)
    {
        _subscription = _rawCelsius
            .Keep(static value => value >= -273.15)
            .Map(static value => value * 9d / 5d + 32d)
            .SubscribeSafe(publishFahrenheit, static error => Console.Error.WriteLine(error));
    }

    public void Publish(double celsius) => _rawCelsius.OnNext(celsius);

    public void Dispose()
    {
        _subscription.Dispose();
        _rawCelsius.Dispose();
    }
}
