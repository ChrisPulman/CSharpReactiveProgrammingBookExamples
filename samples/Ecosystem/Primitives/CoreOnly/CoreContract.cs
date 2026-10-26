using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;

namespace Ecosystem.Primitives;

public static class CoreContract
{
    public static IObservable<int> Reading(int value) => new AnonymousSignal<int>(observer =>
    {
        observer.OnNext(value);
        observer.OnCompleted();
        return Scope.Empty;
    });
}
