using CP.AnimationRx;
using ReactiveUI.Primitives;
namespace Book.Windows.AvaloniaLean;
public static class AnimationLesson
{
    public static (double X, double Y) Midpoint()
    {
        (double X, double Y) result = default;
        using var subscription = ReactiveUI.Primitives.Signals.Signal.Return(0.5)
            .QuadraticBezier((0, 0), (100, -160), (200, 0)).Subscribe(position => result = position);
        return result;
    }
    public static int LastSpriteFrame()
    {
        var result = -1;
        using var subscription = ReactiveUI.Primitives.Signals.Signal.Return(1.2).SpriteFrames(8).Subscribe(frame => result = frame);
        return result;
    }
    // Call after Avalonia startup; dispose with the view.
    public static IDisposable Move(Avalonia.Controls.Control element, IObservable<(double X, double Y)> positions)
        => positions.ApplyTranslation(element).Subscribe();
}
