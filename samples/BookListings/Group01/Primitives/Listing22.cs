using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public static class Listing22
{
    public static void Run(Action<int> write)
    {
        IObservable<int> values = Signal.Sequence(0, 32)
            .Map(static value => value + 1)
            .Keep(static value => (value & 1) == 0);

        using IDisposable subscription = values.Subscribe(write);
    }
}
