using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public readonly record struct DeviceState(string DeviceId, double Temperature);

public static class Listing25
{
    public static DeviceState Run(Action<double> write)
    {
        using var state = new StateSignal<DeviceState>(new DeviceState("press-1", 20.0));
        using IDisposable subscription = state.Changed.Subscribe(current => write(current.Temperature));
        state.Value = state.Value with { Temperature = 21.5 };
        return state.Value;
    }
}
