using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Primitives.Signals;

public readonly record struct DeviceReading(string DeviceId, double Value);
public sealed record SensorReading(string Tag, double Value, bool GoodQuality);
public sealed record DeviceWrite(int Address, int Value);

public static class AsyncObservers
{
    public static ISignalAsync<DeviceReading> CreateReadings() =>
        ReactiveUI.Primitives.Async.Signals.Signal.Create<DeviceReading>();

    public static async Task<List<DeviceReading>> PersistAsync(string filePath, CancellationToken cancellationToken)
    {
        var persisted = new List<DeviceReading>();
        await using var readings = CreateReadings();
        await using var subscription = await readings.SubscribeAsync(
            async (reading, token) =>
            {
                await File.AppendAllTextAsync(filePath,
                    FormattableString.Invariant($"{reading.DeviceId},{reading.Value}\n"), token).ConfigureAwait(false);
                persisted.Add(reading);
            },
            cancellationToken);
        await readings.OnNextAsync(new DeviceReading("press-1", 42.1), cancellationToken);
        await readings.OnCompletedAsync(Result.Success);
        return persisted;
    }

    public static async Task<List<string>> WriteAndAuditAsync(CancellationToken cancellationToken)
    {
        var operations = new List<string>();
        await using var writes = ReactiveUI.Primitives.Async.Signals.Signal.Create<DeviceWrite>();
        await using var subscription = await writes.SubscribeAsync(
            (write, token) =>
            {
                token.ThrowIfCancellationRequested();
                operations.Add($"write:{write.Address}={write.Value}");
                operations.Add($"audit:{write.Address}");
                return ValueTask.CompletedTask;
            }, cancellationToken);
        await writes.OnNextAsync(new DeviceWrite(40001, 123), cancellationToken);
        return operations;
    }
}

public sealed class ReadingIngestService : IAsyncDisposable
{
    private readonly ISignalAsync<SensorReading> _source;
    private readonly IAsyncDisposable _subscription;
    private ReadingIngestService(ISignalAsync<SensorReading> source, IAsyncDisposable subscription)
    { _source = source; _subscription = subscription; }
    public static async ValueTask<ReadingIngestService> CreateAsync(
        Func<SensorReading, CancellationToken, ValueTask> persistAsync, CancellationToken token)
    {
        var source = ReactiveUI.Primitives.Async.Signals.Signal.Create<SensorReading>();
        var subscription = await source.Keep(static reading => reading.GoodQuality).SubscribeAsync(persistAsync, token);
        return new(source, subscription);
    }
    public ValueTask PublishAsync(SensorReading reading, CancellationToken token) => _source.OnNextAsync(reading, token);
    public async ValueTask DisposeAsync() { await _subscription.DisposeAsync(); await _source.DisposeAsync(); }
}

public static class UiSequencing
{
    public static IDisposable Refresh(ISequencer background, ISequencer ui, Action refresh) =>
        ReactiveUI.Primitives.Signals.Signal.Every(TimeSpan.FromSeconds(1), background).ObserveOn(ui).SubscribeSafe(_ => refresh(), error => throw error);
}

public sealed class TelemetryViewModel : IDisposable
{
    public StateSignal<SensorReading> CurrentReading { get; } = new(new("unknown", 0, false));
    public void Dispose() => CurrentReading.Dispose();
}



