using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Reactive.Threading.Tasks;

namespace BookListings.Core;

public static class BeginnerStreams
{
    public static Task<double[]> AlarmTelemetryAsync(CancellationToken cancellationToken = default)
    {
        double[] readings = { 50, 90, 70, 95 };
        return Observable.Interval(TimeSpan.FromMilliseconds(500))
            .Take(readings.Length)
            .Select(index => readings[(int)index])
            .Where(value => value > 80)
            .ToArray()
            .ToTask(cancellationToken);
    }

    public static async Task<string[]> SearchTextAsync(CancellationToken cancellationToken = default)
    {
        using var queryText = new Subject<string>();
        Task<string[]> result = queryText
            .Throttle(TimeSpan.FromMilliseconds(250))
            .Select(text => text.Trim())
            .DistinctUntilChanged()
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Take(1)
            .ToArray()
            .ToTask(cancellationToken);
        queryText.OnNext("react");
        queryText.OnNext("reacti");
        queryText.OnNext(" reactive ");
        return await result;
    }

    public static async Task<string[]> SharedTimerAsync(CancellationToken cancellationToken = default)
    {
        var values = new List<string>();
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var timer = Observable.Interval(TimeSpan.FromSeconds(1)).Take(2).Publish();
        using var subscriptions = new CompositeDisposable();
        subscriptions.Add(timer.Subscribe(value => values.Add($"A:{value}")));
        subscriptions.Add(timer.Subscribe(value => values.Add($"B:{value}"),
            error => completed.TrySetException(error), () => completed.TrySetResult()));
        using var connection = timer.Connect();
        await completed.Task.WaitAsync(cancellationToken);
        return values.ToArray();
    }
}
