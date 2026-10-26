using CP.AnimationRx.Reactive;
using ReactiveUI.Primitives.Reactive;
namespace Book.Windows.WpfReactive;
public static class AnimationLesson
{
    public static (double X, double Y) Midpoint()
    {
        (double X, double Y) result = default;
        using var subscription = ReactiveUI.Primitives.Reactive.Signals.Signal.Return(0.5)
            .QuadraticBezier((0, 0), (100, -160), (200, 0)).Subscribe(position => result = position);
        return result;
    }
    public static int LastSpriteFrame()
    {
        var result = -1;
        using var subscription = ReactiveUI.Primitives.Reactive.Signals.Signal.Return(1.2).SpriteFrames(8).Subscribe(frame => result = frame);
        return result;
    }
    public static ulong CaptureMemory() => CP.ReactiveUI.Primitives.Windows.Reactive.Desktop.SystemMonitoring.MemoryMonitoring.Capture().UsedPhysicalBytes;
    // Call from an initialized WPF application; retain the subscription lifetime.
    public static IDisposable Fade(System.Windows.UIElement element) => element.OpacityTo(300, 1.0, Ease.SineInOut).Subscribe();
}
