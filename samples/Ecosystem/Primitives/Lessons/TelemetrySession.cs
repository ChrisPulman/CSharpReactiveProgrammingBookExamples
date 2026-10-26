using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Primitives.ObservableEvents;
using ReactiveUI.Primitives.Signals;

namespace Ecosystem.Primitives;

public sealed class TelemetrySession : IDisposable
{
    private readonly Signal<double> _readings = new();
    private readonly IDisposable _projection;
    public StateSignal<double> Latest { get; } = new(0);

    public TelemetrySession()
    {
        _projection = _readings.Keep(static value => double.IsFinite(value))
            .Map(static value => Math.Round(value, 2))
            .SubscribeSafe(value => Latest.Value = value, static error => throw error);
    }

    public void Publish(double value) => _readings.OnNext(value);
    public void Dispose()
    {
        _projection.Dispose();
        _readings.Dispose();
        Latest.Dispose();
    }
}

public static class OrderedAudit
{
    public static async Task<int[]> RunAsync(CancellationToken token)
    {
        var saved = new List<int>();
        await using var source = ReactiveUI.Primitives.Async.Signals.Signal.Create<int>();
        await using var subscription = await source.SubscribeAsync((value, cancellation) =>
        {
            cancellation.ThrowIfCancellationRequested();
            saved.Add(value);
            return ValueTask.CompletedTask;
        }, token);
        await source.OnNextAsync(1, token);
        await source.OnNextAsync(2, token);
        await source.OnCompletedAsync(Result.Success);
        return saved.ToArray();
    }
}

public sealed class DeviceEvents
{
    public event EventHandler? Changed;
    public void Publish() => Changed?.Invoke(this, EventArgs.Empty);
}

public static class GeneratedEvents
{
    public static IDisposable Observe(DeviceEvents device, Action<EventArgs> callback) =>
        device.Events().Changed.SubscribeSafe(callback);
}

public static class OwnedCallback
{
    public static IDisposable Create(Action release) => Scope.Create(release);
}
