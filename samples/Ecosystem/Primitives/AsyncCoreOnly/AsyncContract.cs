using ReactiveUI.Primitives.Async;
using ReactiveUI.Primitives.Async.Signals;

namespace Ecosystem.Primitives;

public static class AsyncContract
{
    public static ISignalAsync<int> Create() => ReactiveUI.Primitives.Async.Signals.Signal.Create<int>();
}
