using TUnit.Core;
using TUnit.Assertions;
using Book.Windows.AvaloniaReactive;
public class AvaloniaReactiveAnimationTests
{
    [Test] public async Task Midpoint_UsesControlPointWeight()
    {
        var point = AnimationLesson.Midpoint();
        await Assert.That(point.X).IsEqualTo(100.0);
        await Assert.That(point.Y).IsEqualTo(-80.0);
    }
    [Test] public async Task LastSpriteFrame_ClampsOvershoot()
    { await Assert.That(AnimationLesson.LastSpriteFrame()).IsEqualTo(7); }
}
