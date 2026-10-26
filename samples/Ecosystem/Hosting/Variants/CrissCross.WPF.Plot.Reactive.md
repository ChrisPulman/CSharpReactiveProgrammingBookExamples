# CrissCross.WPF.Plot.Reactive: concrete UI recipe

Version: 5.0.1. Track: System.Reactive. Source: [src/CrissCross.WPF.Plot/ReactivePlotBinder.cs](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.WPF.Plot/ReactivePlotBinder.cs).

CreateTemperatureSeries normalizes three numeric XY points with a stable name and axis zero. Publish CreateTemperatureSeries().ToUpdate(PlotType.Line) through the stream passed to CreateChart, after placing and activating the returned LiveChart in a WPF view. Expect a connected line through 79, 85 and 82. ReactivePlotSources invokes ReactivePlotBinder and the real internal WpfReactivePlotAdapterFactory. BindSeries exposes that same real adapter path for an already initialized LiveChartViewModel; dispose the returned connection when its owning view deactivates. Choose either chart-managed binding or explicit BindSeries ownership for each series. Unequal XY counts fail in PlotSeriesData construction.

```csharp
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
```

Build from the Hosting directory:

```powershell
dotnet build "Variants/Probe.CrissCross.WPF.Plot.Reactive/Probe.CrissCross.WPF.Plot.Reactive.csproj"
```

Run control creation and updates on the platform UI thread (STA for WPF) after ReactiveUI startup and theme resource initialization. Resolve the host-owned DeviceSession and map readings into normalized plot updates; the host owns connection shutdown and the view owns subscriptions. This class library is not a UI entry point. No build or runtime verification was performed in this revision; displaying controls requires an executable platform application.

