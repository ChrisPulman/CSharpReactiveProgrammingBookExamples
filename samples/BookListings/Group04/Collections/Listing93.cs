using System.Reactive.Linq;

namespace BookListings.Collections;

public readonly record struct RunningAverage(long Count, double Sum)
{
    public double Value => Count == 0 ? 0 : Sum / Count;
}
public readonly record struct PressureSample(double Bar);

public static class PressureAverages
{
    public static IObservable<double> Calculate(IObservable<PressureSample> pressure) => pressure
        .Scan(new RunningAverage(0, 0), static (state, sample) =>
            new RunningAverage(state.Count + 1, state.Sum + sample.Bar))
        .Select(static state => state.Value)
        .DistinctUntilChanged();
}

public sealed class RunningAverageTests
{
    [Test]
    public async Task Listing93_AccumulatesWithoutRetainingSamples()
    {
        IObservable<PressureSample> pressure = new[] { new PressureSample(2), new PressureSample(4), new PressureSample(3) }.ToObservable();
        IObservable<double> averagePressure = PressureAverages.Calculate(pressure);
        double[] averages = await averagePressure.ToArray();
        await Assert.That(string.Join(",", averages)).IsEqualTo("2,3");
    }
}
