using CP.ReactiveUI.Primitives.Windows.Operations;
using CP.ReactiveUI.Primitives.Windows.Integrations.Browser;
using ReactiveUI.Primitives;
namespace Book.Windows.CoreAndIntegrations;
public static class OperationLesson
{
    public static (int Before, int After, int Result) ColdOperation()
    {
        int calls = 0, result = 0;
        var stream = WindowsOperation.From(() => ++calls).Select(value => value * 10).Observe();
        var before = calls;
        using var first = stream.Subscribe(value => result = value);
        using var second = stream.Subscribe(value => result = value);
        return (before, calls, result);
    }
    public static int ParseLegacyBrowserVersion(string value) => InternetExplorerVersion.GetMajorVersion(value);
    public static Task<int> ReadAsync(CancellationToken token) => WindowsOperation.FromTask(async cancellation =>
    {
        await Task.Delay(10, cancellation);
        return 42;
    }).ExecuteAsync(token);
}
