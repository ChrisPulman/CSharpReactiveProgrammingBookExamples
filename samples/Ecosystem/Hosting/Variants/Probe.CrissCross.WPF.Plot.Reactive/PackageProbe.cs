using Plot = CrissCross.Reactive.WPF.Plot;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static Plot.PlotSeriesData CreateTemperatureSeries() =>
        Plot.PlotSeriesData.Numeric("Tank temperature", 0,
            new double[] { 0, 1, 2 }, new double[] { 79, 85, 82 });

    public static Plot.LiveChart CreateChart(IObservable<Plot.ReactivePlotUpdate> updates)
    {
        var source = Plot.ReactivePlotSource.FromUpdates(
            new Plot.PlotSeriesKey("Tank temperature", 0), Plot.PlotType.Line,
            updates, Plot.PlotXAxisKind.Numeric);
        return new Plot.LiveChart
        {
            TitleContent = "Tank temperature (°C)",
            ReactivePlotSources = new Plot.IReactivePlotSource[] { source },
        };
    }

    public static Plot.IReactivePlotConnection BindSeries(
        Plot.LiveChartViewModel chart, IObservable<Plot.ReactivePlotUpdate> updates)
    {
        var source = Plot.ReactivePlotSource.FromUpdates(
            new Plot.PlotSeriesKey("Tank temperature", 0), Plot.PlotType.Line,
            updates, Plot.PlotXAxisKind.Numeric);
        return new Plot.ReactivePlotBinder().Bind(chart,
            new Plot.IReactivePlotSource[] { source });
    }
}

