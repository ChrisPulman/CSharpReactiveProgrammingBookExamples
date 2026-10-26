using ReactiveUI.Primitives.R3Bridge;

public static class Listing18
{
    // Reference ReactiveUI.Primitives, ReactiveUI.Primitives.R3Bridge.Generator, and R3.
    public static IObservable<int> ToPrimitives(R3.Observable<int> source) =>
        source.AsPrimitivesSignal();

    public static R3.Observable<int> ToR3(IObservable<int> source) =>
        source.AsR3Observable();
}
