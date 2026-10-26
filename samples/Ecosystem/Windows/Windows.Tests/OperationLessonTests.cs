using TUnit.Core;
using TUnit.Assertions;
using Book.Windows.CoreAndIntegrations;
public class OperationLessonTests
{
    [Test] public async Task ColdOperation_EachSubscriptionExecutesOnce()
    {
        var result = OperationLesson.ColdOperation();
        await Assert.That(result.Before).IsEqualTo(0);
        await Assert.That(result.After).IsEqualTo(2);
        await Assert.That(result.Result).IsEqualTo(20);
    }
    [Test] public async Task ParseLegacyBrowserVersion_ExtractsMajor()
    {
        await Assert.That(OperationLesson.ParseLegacyBrowserVersion("11.0.9600")).IsEqualTo(11);
        await Assert.That(OperationLesson.ParseLegacyBrowserVersion("unknown")).IsEqualTo(0);
    }
    [Test] public async Task ReadAsync_CancellationPropagates()
    {
        using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        await Assert.That(async () => await OperationLesson.ReadAsync(cancellation.Token)).Throws<TaskCanceledException>();
    }
}
