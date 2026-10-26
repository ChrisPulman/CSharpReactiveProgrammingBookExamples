using System.Reactive.Threading.Tasks;
using CrissCross;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Primitives.Async;

public class CollectionBoundaryTests
{
    [Test]
    public async Task Changes_ThroughBclBoundary_IncludeInsertAndUpdate()
    {
        await Assert.That(CollectionBoundary.ObserveChanges()).IsEquivalentTo(new[] { 1, 1 });
        await Assert.That(await CollectionBoundary.ReadAcrossAsyncBoundary()).IsEqualTo(42);
        await Assert.That(CollectionBoundary.CountRxPairs()).IsEqualTo(2);
    }
}

public class NavigationCompositionTests
{
    [Test]
    public async Task Registry_ResolvesRegisteredViewModelAndView()
    {
        using var services = NavigationComposition.CreateServices();
        var navigator = services.GetRequiredService<INavigationRegistry>().CreateNavigator(services);
        var home = await navigator.NavigateViewModel(typeof(HomeViewModel), new NavigationRequestOptions()).ToTask();
        await Assert.That(home.ViewModel).IsTypeOf<HomeViewModel>();
        await Assert.That(home.View).IsTypeOf<HomeView>();
        var device = await navigator.NavigateViewModel(typeof(DeviceViewModel), new NavigationRequestOptions()).ToTask();
        await Assert.That(device.ViewModel).IsTypeOf<DeviceViewModel>();
        await Assert.That(device.View).IsTypeOf<DeviceView>();
    }
}

public class DeviceCacheTests
{
    [Test]
    public async Task Upsert_UpdatesValueAndAreaMembership()
    {
        var sequencer = new QueuedViewSequencer();
        using var cache = new DeviceCache(sequencer);
        cache.Upsert(new("press", "Packaging", 1));
        await sequencer.RunPendingAsync();
        cache.Upsert(new("oven", "Baking", 4));
        await sequencer.RunPendingAsync();
        await Assert.That(cache.PackagingDevices.Count).IsEqualTo(1);
        cache.Upsert(new("press", "Packaging", 2));
        await sequencer.RunPendingAsync();
        await Assert.That(cache.PackagingDevices.Single().Value).IsEqualTo(2);
        cache.Upsert(new("press", "Baking", 3));
        await sequencer.RunPendingAsync();
        await Assert.That(cache.PackagingDevices.Count).IsEqualTo(0);
        cache.Upsert(new("oven", "Packaging", 5));
        await sequencer.RunPendingAsync();
        await Assert.That(cache.PackagingDevices.Single().Tag).IsEqualTo("oven");
    }
}

public class PlcPollerTests
{
    [Test]
    public async Task Polling_PublishesReadAndDisposalCancelsPendingDelay()
    {
        var received = new TaskCompletionSource<PlcTag<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
        var delayEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var poller = new PlcPoller<int>();
        await using var subscription = await poller.Tags.SubscribeAsync((tag, _) =>
        { received.TrySetResult(tag); return ValueTask.CompletedTask; });
        var expected = new PlcTag<int>("plc", "40001", 42, true, DateTimeOffset.UnixEpoch);
        poller.Start(_ => ValueTask.FromResult(expected), TimeSpan.FromMilliseconds(250), async (_, token) =>
        { delayEntered.TrySetResult(); await Task.Delay(Timeout.InfiniteTimeSpan, token); });
        await delayEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Assert.That(await received.Task).IsEqualTo(expected);
        await poller.DisposeAsync();
    }

    [Test]
    public async Task ReadFailure_IsPropagatedDuringDisposal()
    {
        var poller = new PlcPoller<int>();
        poller.Start(_ => ValueTask.FromException<PlcTag<int>>(new IOException("PLC unavailable")), TimeSpan.Zero);
        await Assert.That(async () => await poller.DisposeAsync()).Throws<IOException>();
    }
}


internal sealed class QueuedViewSequencer : ReactiveUI.Primitives.Concurrency.ISequencer
{
    private readonly Lock _gate = new();
    private readonly Queue<ReactiveUI.Primitives.Concurrency.IWorkItem> _items = new();
    private TaskCompletionSource _available = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public DateTimeOffset Now => ReactiveUI.Primitives.Concurrency.Sequencer.Immediate.Now;
    public long Timestamp => ReactiveUI.Primitives.Concurrency.Sequencer.Immediate.Timestamp;
    public void Schedule(ReactiveUI.Primitives.Concurrency.IWorkItem item)
    {
        lock (_gate)
        {
            _items.Enqueue(item);
            _available.TrySetResult();
        }
    }
    public void Schedule(ReactiveUI.Primitives.Concurrency.IWorkItem item, long dueTimestamp) => Schedule(item);
    public async Task RunPendingAsync()
    {
        Task available;
        lock (_gate) available = _available.Task;
        await available.WaitAsync(TimeSpan.FromSeconds(5));
        while (true)
        {
            ReactiveUI.Primitives.Concurrency.IWorkItem item;
            lock (_gate)
            {
                if (_items.Count == 0)
                {
                    _available = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    return;
                }
                item = _items.Dequeue();
            }
            item.Execute();
        }
    }
}