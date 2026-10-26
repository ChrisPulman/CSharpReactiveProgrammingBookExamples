using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;

namespace FactoryScope.Blazor;

public sealed class DeviceEventStreamService : IAsyncDisposable
{
    private readonly ISignalAsync<DeviceEvent> eventsSubject = Signal.Create<DeviceEvent>();
    private CancellationTokenSource? simulationCts;
    private Task? simulationTask;

    public IObservableAsync<DeviceEvent> Events => eventsSubject.Values;

    public void StartSimulation()
    {
        if (simulationTask is not null)
        {
            return;
        }

        simulationCts = new CancellationTokenSource();
        simulationTask = RunSimulationAsync(simulationCts.Token);
    }

    public async ValueTask PublishEventAsync(DeviceEvent evt, CancellationToken cancellationToken = default)
    {
        await eventsSubject.OnNextAsync(evt, cancellationToken);
    }

    private async Task RunSimulationAsync(CancellationToken cancellationToken)
    {
        var index = 0;
        while (!cancellationToken.IsCancellationRequested)
        {
            index++;
            var severity = index % 4 == 0 ? "Warning" : "Info";
            await eventsSubject.OnNextAsync(
                new DeviceEvent($"sim-{(index % 3) + 1}", $"Heartbeat {index}", severity, DateTimeOffset.UtcNow),
                cancellationToken);
            await Task.Delay(750, cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (simulationCts is not null)
        {
            await simulationCts.CancelAsync();
            simulationCts.Dispose();
        }

        if (simulationTask is not null)
        {
            try
            {
                await simulationTask;
            }
            catch (OperationCanceledException)
            {
            }
        }

        await eventsSubject.DisposeAsync();
    }
}

