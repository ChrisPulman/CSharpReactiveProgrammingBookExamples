using ReactiveUI.Reactive.Builder;
using ReactiveUI;
using ReactiveUI.Reactive;
using System.IO;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using DynamicData;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;
namespace BookListings.Resources;

public sealed class ResourceListingsTests
{
    /// <summary>Verifies typed and boxed streams preserve counter values and their element types.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing79()
    {
        IObservable<long> typed = ResourceStreams.TypedCounterValues(Observable.Return(new CounterSample("count", 4)));
        IObservable<object> boxed = ResourceStreams.BoxedCounterValues(Observable.Return(new CounterSample("count", 4)));
        var typedValues = await typed.ToList();
        var boxedValues = await boxed.ToList();
        await Assert.That(typedValues[0]).IsEqualTo(4L);
        await Assert.That(boxedValues[0] is long).IsTrue();
        await Assert.That((long)boxedValues[0]).IsEqualTo(typedValues[0]);
    }
    /// <summary>Verifies complete UTF8 prices and rejects invalid suffixes.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing80()
    {
        ReadOnlyMemory<byte>[] payloads = [Encoding.UTF8.GetBytes("pump,12.5"), Encoding.UTF8.GetBytes("pump,12junk")];
        var result = await ResourceStreams.Prices(payloads.ToObservable()).ToList();
        await Assert.That(result.Count).IsEqualTo(1);
        await Assert.That(result[0]).IsEqualTo(12.5m);
    }
    /// <summary>Verifies state deduplication and event cache entries.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing81()
    {
        var state = new DeviceState("pump", 12);
        await Assert.That((await ResourceStreams.Latest(new[] { state, state }.ToObservable()).ToList()).Count).IsEqualTo(1);
        using var source = new Subject<EventEnvelope>();
        using var cache = ResourceStreams.Recent(source).AsObservableCache();
        source.OnNext(new("event"));
        await Assert.That(cache.Count).IsEqualTo(1);
    }
    /// <summary>Verifies native buffer ownership and idempotent disposal.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing82()
    {
        using var buffer = new NativeBuffer(8);
        buffer.Span[0] = 42;
        await Assert.That(buffer.Span[0]).IsEqualTo((byte)42);
        buffer.Dispose(); buffer.Dispose();
        await Assert.That(() => { _ = buffer.Span.Length; }).Throws<ObjectDisposedException>();
    }
    /// <summary>Verifies cache hits and asynchronous read misses.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing83()
    {
        var reader = new DeviceReader((id, _) => Task.FromResult(new DeviceState(id, 20)));
        reader.Cache(new("cached", 10));
        await Assert.That(reader.GetCachedOrReadAsync("cached", default).IsCompletedSuccessfully).IsTrue();
        await Assert.That((await reader.States(Observable.Return(new DeviceRequest("fresh")))).Pressure).IsEqualTo(20);
    }
    /// <summary>Verifies WPF binding construction on an STA thread.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing84()
    {
        var completion = new TaskCompletionSource<bool>();
        var thread = new Thread(() => { try { _ = System.Windows.Threading.Dispatcher.CurrentDispatcher; RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp(); var view = new PumpView { ViewModel = new PumpViewModel() }; view.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.FrameworkElement.LoadedEvent)); view.ViewModel.PressureText = "42 bar"; System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Background); bool bound = view.PressureTextBlock.Text == "42 bar"; view.ResetButton.Command.Execute(null); System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Background); bool reset = view.ViewModel.ResetCount == 1; view.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.FrameworkElement.UnloadedEvent)); view.ViewModel.PressureText = "99 bar"; System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Background); completion.SetResult(bound && reset && view.PressureTextBlock.Text == "42 bar"); } catch (Exception ex) { completion.SetException(ex); } });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        await Assert.That(await completion.Task).IsTrue();
    }
    /// <summary>Verifies serialized device commands preserve reply order.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing85()
    {
        using var sender = new DeviceSender((command, _) => Task.FromResult(new DeviceReply(command.Id)));
        var replies = await sender.Replies(new[] { new DeviceCommand("a"), new DeviceCommand("b") }.ToObservable()).ToList();
        await Assert.That(string.Join(",", replies.Select(reply => reply.Id))).IsEqualTo("a,b");
    }
    /// <summary>Verifies hub disposal detaches and completes once.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing86()
    {
        using var source = new Subject<TelemetrySample>(); using var hub = new TelemetryHub(source);
        int completed = 0; using var subscription = hub.Samples.Subscribe(_ => { }, () => completed++);
        hub.Dispose(); hub.Dispose();
        await Assert.That(source.HasObservers).IsFalse(); await Assert.That(completed).IsEqualTo(1);
    }
    /// <summary>Verifies weak delivery and explicit subscription disposal.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing87()
    {
        using var alerts = new Subject<Alert>(); var dashboard = new DashboardViewModel();
        using var subscription = dashboard.Observe(alerts); alerts.OnNext(new("pressure"));
        await Assert.That(dashboard.LastAlert).IsEqualTo("pressure"); subscription.Dispose(); await Assert.That(alerts.HasObservers).IsFalse();
    }
    /// <summary>Verifies watcher event subscription can be safely detached.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing88()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        try
        {
            using var watcher = new TestWatcher(path) { EnableRaisingEvents = true };
            var changed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var subscription = ResourceStreams.Changes(watcher).Subscribe(_ => changed.TrySetResult(true));
            File.WriteAllText(Path.Combine(path, "reading.txt"), "12");
            await Assert.That(await changed.Task.WaitAsync(TimeSpan.FromSeconds(10))).IsTrue();
            subscription.Dispose();
            int received = 0;
            using var detached = ResourceStreams.Changes(watcher).Subscribe(_ => received++);
            watcher.Notify();
            await Assert.That(received).IsEqualTo(1);
            detached.Dispose(); watcher.Notify();
            await Assert.That(received).IsEqualTo(1);
        }
        finally { Directory.Delete(path, true); }    }
    /// <summary>Verifies only alarm readings become keys.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing89()
    {
        var result = await ResourceStreams.AlarmKeys(new[] { new DeviceReading("a", 1, false), new DeviceReading("b", 2, true) }.ToObservable()).ToList();
        await Assert.That(result.Count).IsEqualTo(1); await Assert.That(result[0]).IsEqualTo(new AlarmKey("b", 2));
    }
    /// <summary>Verifies locked state reads reflect updates.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing90() { var store = new DeviceStateStore(); store.Update(new("pump", 7)); await Assert.That(store.ReadCurrent()).IsEqualTo(new DeviceState("pump", 7)); }
    /// <summary>Verifies async shutdown detaches messages and closes once.</summary><returns>A task representing the asynchronous test.</returns>
    [Test] public async Task Listing91()
    {
        var connection = new Connection(); using var messages = new Subject<FeedMessage>();
        await using var session = new AsyncFeedSession(connection, messages); messages.OnNext(new("active"));
        await session.DisposeAsync(); await session.DisposeAsync(); messages.OnNext(new("late"));
        await Assert.That(connection.CloseCount).IsEqualTo(1); await Assert.That(session.LastMessage).IsEqualTo("active"); await Assert.That(messages.HasObservers).IsFalse();
    }
    private sealed class TestWatcher(string path) : FileSystemWatcher(path)
    {
        public void Notify() => OnChanged(new FileSystemEventArgs(WatcherChangeTypes.Changed, Path, "manual.txt"));
    }
    private sealed class Connection : IAsyncConnection { public int CloseCount { get; private set; } public ValueTask CloseAsync() { CloseCount++; return ValueTask.CompletedTask; } }
}






