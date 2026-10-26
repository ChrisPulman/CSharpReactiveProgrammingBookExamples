using System.Reactive.Linq;

namespace BookListings.Streams;

public static class TemperatureProcessing
{
    public static IDisposable Connect(IObservable<TemperatureSample> samples, Action<TemperatureSample> process) =>
        samples.Where(static sample => sample.Celsius is > -40 and < 250).Subscribe(process);
}
