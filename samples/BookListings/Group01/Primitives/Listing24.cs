using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public static class Listing24
{
    public static void Run(Action<int> write)
    {
        using var signal = new Signal<int>();
        using IDisposable subscription = signal.Subscribe(write);
        signal.OnNext(42);
        signal.OnCompleted();
    }
}
