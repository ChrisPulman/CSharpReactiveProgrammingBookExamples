using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Reactive.Disposables;
using Microsoft.Reactive.Testing;
namespace BookListings.Core;

public static class Streams
{
    public static double[] AlarmTelemetry(TestScheduler scheduler)
    {
        var values = new List<double>();
        var telemetry = Observable.Interval(TimeSpan.FromMilliseconds(500), scheduler)
            .Select(index => new[] { 50.0, 90.0, 70.0, 95.0 }[(int)index % 4])
            .Publish().RefCount();
        using var subscription = telemetry.Where(value => value > 80).Subscribe(values.Add);
        scheduler.AdvanceBy(TimeSpan.FromSeconds(2).Ticks);
        return values.ToArray();
    }

    public static string[] SearchText(TestScheduler scheduler)
    {
        using var queryText = new Subject<string>();
        var searches = new List<string>();
        using var subscription = queryText.Throttle(TimeSpan.FromMilliseconds(250), scheduler)
            .Select(static text => text.Trim()).DistinctUntilChanged()
            .Where(static text => !string.IsNullOrWhiteSpace(text)).Subscribe(searches.Add);
        queryText.OnNext("react"); queryText.OnNext("reacti"); queryText.OnNext("reactive");
        scheduler.AdvanceBy(TimeSpan.FromMilliseconds(300).Ticks);
        queryText.OnNext(" reactive ");
        scheduler.AdvanceBy(TimeSpan.FromMilliseconds(300).Ticks);
        queryText.OnCompleted();
        return searches.ToArray();
    }

    public static string[] SharedTimer(TestScheduler scheduler)
    {
        var values = new List<string>();
        using var subscriptions = new CompositeDisposable();
        var timer = Observable.Interval(TimeSpan.FromSeconds(1), scheduler).Publish().RefCount();
        subscriptions.Add(timer.Subscribe(value => values.Add($"A:{value}")));
        subscriptions.Add(timer.Subscribe(value => values.Add($"B:{value}")));
        scheduler.AdvanceBy(TimeSpan.FromSeconds(2).Ticks);
        subscriptions.Dispose();
        scheduler.AdvanceBy(TimeSpan.FromSeconds(2).Ticks);
        return values.ToArray();
    }

    public static int[] EvenValues()
    {
        var result = new List<int>();
        IObservable<int> values = Observable.Range(0, 32)
            .Select(static value => value + 1).Where(static value => (value & 1) == 0);
        using var subscription = values.Subscribe(result.Add);
        return result.ToArray();
    }

    public static int[] SubjectValues()
    {
        var result = new List<int>();
        using var subject = new Subject<int>();
        using var subscription = subject.Subscribe(result.Add);
        subject.OnNext(42); subject.OnCompleted(); subject.OnNext(99);
        return result.ToArray();
    }
}
