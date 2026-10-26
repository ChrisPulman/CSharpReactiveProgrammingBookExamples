using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public enum DeviceConnectionState
{
    Offline,
    Connecting,
    Running,
    Faulted
}

public sealed class DeviceStatus : IDisposable
{
    private readonly StateSignal<DeviceConnectionState> _state = new(DeviceConnectionState.Offline);
    private readonly IDisposable _logSubscription;

    public DeviceStatus()
    {
        _logSubscription = _state.Changed
            .SubscribeSafe(
                static state => Console.WriteLine($"state={state}"),
                static error => Console.Error.WriteLine(error));
    }

    public DeviceConnectionState Current => _state.Value;

    public void MarkRunning() => _state.Value = DeviceConnectionState.Running;

    public void Dispose()
    {
        _logSubscription.Dispose();
        _state.Dispose();
    }
}
