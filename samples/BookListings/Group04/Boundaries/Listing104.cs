using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;

public sealed record PlcTag<T>(string Device, string Address, T Value, bool GoodQuality, DateTimeOffset Timestamp);

public sealed class PlcPoller<T> : IAsyncDisposable
{
    private readonly ISignalAsync<PlcTag<T>> _tags = Signal.Create<PlcTag<T>>();
    private readonly CancellationTokenSource _stop = new();
    private Task? _loop;
    public IObservableAsync<PlcTag<T>> Tags => _tags.Values;

    // Subscribe before starting so the first read cannot race subscription setup.
    public void Start(Func<CancellationToken, ValueTask<PlcTag<T>>> readAsync,
        TimeSpan interval, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
    {
        ArgumentNullException.ThrowIfNull(readAsync);
        if (_loop is not null) throw new InvalidOperationException("Polling already started.");
        _loop = PollAsync(readAsync, interval, delayAsync ?? Task.Delay, _stop.Token);
    }

    private async Task PollAsync(Func<CancellationToken, ValueTask<PlcTag<T>>> readAsync,
        TimeSpan interval, Func<TimeSpan, CancellationToken, Task> delayAsync, CancellationToken token)
    {
        while (true)
        {
            token.ThrowIfCancellationRequested();
            var tag = await readAsync(token).ConfigureAwait(false);
            await _tags.OnNextAsync(tag, token).ConfigureAwait(false);
            await delayAsync(interval, token).ConfigureAwait(false);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync().ConfigureAwait(false);
        try { if (_loop is not null) await _loop.ConfigureAwait(false); }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        finally { _stop.Dispose(); await _tags.DisposeAsync().ConfigureAwait(false); }
    }
}

