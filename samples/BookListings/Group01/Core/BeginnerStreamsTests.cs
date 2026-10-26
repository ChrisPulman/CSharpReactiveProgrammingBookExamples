namespace BookListings.Core;

public sealed class BeginnerStreamsTests
{
    /// <summary>Verifies the finite real timer emits only readings above the alarm threshold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listing1_FiniteAlarmEmits90And95()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        double[] alarms = await BeginnerStreams.AlarmTelemetryAsync(timeout.Token);
        await Assert.That(alarms.SequenceEqual(new double[] { 90, 95 })).IsTrue();
    }

    /// <summary>Verifies the real debounce publishes the normalized final query.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listing2_FiniteDebounceEmitsReactive()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        string[] searches = await BeginnerStreams.SearchTextAsync(timeout.Token);
        await Assert.That(searches.SequenceEqual(new[] { "reactive" })).IsTrue();
    }

    /// <summary>Verifies two subscribers receive both ticks of one explicitly connected timer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listing3_ConnectedTimerEmitsBothTicksToBothSubscribers()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        string[] values = await BeginnerStreams.SharedTimerAsync(timeout.Token);
        await Assert.That(values.SequenceEqual(new[] { "A:0", "B:0", "A:1", "B:1" })).IsTrue();
    }
}

