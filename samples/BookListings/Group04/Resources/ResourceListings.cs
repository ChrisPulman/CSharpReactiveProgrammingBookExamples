using System.Buffers.Text;
using System.Collections.Concurrent;
using System.IO;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.InteropServices;
using System.Windows.Controls;
using DynamicData;
using ReactiveUI;
using ReactiveUI.Reactive;

namespace BookListings.Resources;

public readonly record struct CounterSample(string Name, long Value);
public readonly record struct DeviceState(string Id, int Pressure)
{
    public static DeviceState Empty => new("", 0);
}
public sealed record EventEnvelope(string Id);
public sealed record DeviceRequest(string DeviceId);
public sealed record DeviceCommand(string Id);
public sealed record DeviceReply(string Id);
public readonly record struct TelemetrySample(int Value);
public sealed record Alert(string Message);
public sealed record DeviceReading(string DeviceId, int Code, bool IsAlarm);
public readonly record struct AlarmKey(string DeviceId, int Code);
public sealed record FeedMessage(string Text);

public static class ResourceStreams
{
    // Listing 79: compare a typed value stream with an explicit object boundary.
    public static IObservable<long> TypedCounterValues(IObservable<CounterSample> source) =>
        source.Select(static sample => sample.Value);
    public static IObservable<object> BoxedCounterValues(IObservable<CounterSample> source) =>
        source.Select(static sample => (object)sample.Value);
    // Listing 80: reject trailing bytes rather than accepting a numeric prefix.
    public static bool TryParsePrice(ReadOnlySpan<byte> payload, out decimal price)
    {
        int comma = payload.IndexOf((byte)',');
        price = 0;
        return comma >= 0 && Utf8Parser.TryParse(payload[(comma + 1)..], out price, out int consumed)
            && consumed == payload.Length - comma - 1;
    }
    public static IObservable<decimal> Prices(IObservable<ReadOnlyMemory<byte>> payloads) => payloads
        .Select(static payload => TryParsePrice(payload.Span, out var price) ? price : (decimal?)null)
        .Where(static price => price.HasValue).Select(static price => price.GetValueOrDefault());
    // Listing 81: latest state replay is bounded; event history has age and count limits.
    public static IObservable<DeviceState> Latest(IObservable<DeviceState> source) => source.DistinctUntilChanged().Replay(1).RefCount();
    public static IObservable<IChangeSet<EventEnvelope, string>> Recent(IObservable<EventEnvelope> events) =>
        events.ToObservableChangeSet(item => item.Id, expireAfter: _ => TimeSpan.FromMinutes(10), limitSizeTo: 50_000);
    // Listing 88: disposing the subscription removes the event handler.
    public static IObservable<FileSystemEventArgs> Changes(FileSystemWatcher watcher) =>
        Observable.FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(handler => watcher.Changed += handler,
            handler => watcher.Changed -= handler).Select(static pattern => pattern.EventArgs);
    // Listing 89: static delegates retain no owner instance.
    public static IObservable<AlarmKey> AlarmKeys(IObservable<DeviceReading> readings) => readings
        .Where(static reading => reading.IsAlarm).Select(static reading => new AlarmKey(reading.DeviceId, reading.Code));
}

// Listing 82: the owner must not dispose while callers use a borrowed span.
public unsafe sealed class NativeBuffer : IDisposable
{
    private byte* _pointer;
    public NativeBuffer(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        Length = length;
        _pointer = (byte*)NativeMemory.Alloc((nuint)length);
    }
    public int Length { get; }
    public Span<byte> Span => _pointer is null ? throw new ObjectDisposedException(nameof(NativeBuffer)) : new(_pointer, Length);
    public void Dispose()
    {
        if (_pointer is null) return;
        NativeMemory.Free(_pointer);
        _pointer = null;
    }
}

// Listing 83: cache hits avoid constructing an asynchronous state machine.
public sealed class DeviceReader(Func<string, CancellationToken, Task<DeviceState>> read)
{
    private readonly ConcurrentDictionary<string, DeviceState> _cache = new();
    public void Cache(DeviceState state) => _cache[state.Id] = state;
    public ValueTask<DeviceState> GetCachedOrReadAsync(string deviceId, CancellationToken cancellationToken) =>
        _cache.TryGetValue(deviceId, out var state) ? ValueTask.FromResult(state) : new(read(deviceId, cancellationToken));
    public IObservable<DeviceState> States(IObservable<DeviceRequest> requests) => requests
        .Select(request => Observable.FromAsync(ct => GetCachedOrReadAsync(request.DeviceId, ct).AsTask())).Merge(8);
}

// Listing 84: activation owns the binding subscriptions.
public sealed class PumpViewModel : ReactiveObject
{
    private string _pressureText = "12 bar";
    public string PressureText { get => _pressureText; set => this.RaiseAndSetIfChanged(ref _pressureText, value); }
    public int ResetCount { get; private set; }
    public ReactiveCommand<Unit, Unit> Reset { get; }
    public PumpViewModel() => Reset = ReactiveCommand.Create(() => { ResetCount++; });
}
public sealed class PumpView : ReactiveUserControl<PumpViewModel>
{
    public TextBlock PressureTextBlock { get; } = new();
    public Button ResetButton { get; } = new();
    public PumpView()
    {
        var panel = new StackPanel();
        panel.Children.Add(PressureTextBlock);
        panel.Children.Add(ResetButton);
        Content = panel;
        this.WhenActivated(disposables =>
        {
            disposables.Add(this.OneWayBind(ViewModel, vm => vm.PressureText, view => view.PressureTextBlock.Text));
            disposables.Add(this.BindCommand(ViewModel, vm => vm.Reset, view => view.ResetButton));
        });
    }
}

// Listing 85: serialize access and release the gate even after failure.
public sealed class DeviceSender(Func<DeviceCommand, CancellationToken, Task<DeviceReply>> send) : IDisposable
{
    private readonly SemaphoreSlim _deviceGate = new(1, 1);
    public IObservable<DeviceReply> Replies(IObservable<DeviceCommand> commands) => commands
        .Select(command => Observable.FromAsync(async ct =>
        {
            await _deviceGate.WaitAsync(ct).ConfigureAwait(false);
            try { return await send(command, ct).ConfigureAwait(false); }
            finally { _deviceGate.Release(); }
        })).Merge(1);
    public void Dispose() => _deviceGate.Dispose();
}

// Listing 86: disposal is idempotent and completes observers once.
public sealed class TelemetryHub : IDisposable
{
    private readonly Subject<TelemetrySample> _samples = new();
    private readonly IDisposable _upstream;
    private int _disposed;
    public TelemetryHub(IObservable<TelemetrySample> source) => _upstream = source.Subscribe(_samples);
    public IObservable<TelemetrySample> Samples => _samples.AsObservable();
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        _upstream.Dispose();
        _samples.OnCompleted();
        _samples.Dispose();
    }
}

// Listing 87: retain only a weak target, while the caller owns the subscription.
public sealed class DashboardViewModel
{
    public string LastAlert { get; private set; } = "";
    public void Apply(Alert alert) => LastAlert = alert.Message;
    public IDisposable Observe(IObservable<Alert> alerts)
    {
        WeakReference<DashboardViewModel> weakTarget = new(this);
        return alerts.Subscribe(alert => { if (weakTarget.TryGetTarget(out var target)) target.Apply(alert); });
    }
}

// Listing 90: use the same lock for both reads and writes.
public sealed class DeviceStateStore
{
    private readonly object _sync = new();
    private DeviceState _current = DeviceState.Empty;
    public void Update(DeviceState next) { lock (_sync) { _current = next; } }
    public DeviceState ReadCurrent() { lock (_sync) { return _current; } }
}

public interface IAsyncConnection { ValueTask CloseAsync(); }
// Listing 91: stop messages before awaiting connection shutdown.
public sealed class AsyncFeedSession : IAsyncDisposable
{
    private readonly IDisposable _subscription;
    private readonly IAsyncConnection _connection;
    private int _disposed;
    public string LastMessage { get; private set; } = "";
    public AsyncFeedSession(IAsyncConnection connection, IObservable<FeedMessage> messages)
    {
        _connection = connection;
        _subscription = messages.Subscribe(message => LastMessage = message.Text);
    }
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        _subscription.Dispose();
        await _connection.CloseAsync().ConfigureAwait(false);
    }
}




