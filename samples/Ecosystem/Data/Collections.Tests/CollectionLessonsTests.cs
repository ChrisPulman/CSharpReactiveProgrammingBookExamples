using Book.Data;

public sealed class CollectionLessonsTests
{
    /// <summary>Replacement by key preserves only the valid unique tag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DynamicCache_FiltersQualityAndReplacesIdentity() =>
        await Assert.That(CollectionLessons.DynamicCache()).IsEqualTo(1);

    /// <summary>The lean collection accepts individual and range additions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeanList_AppendsRange() =>
        await Assert.That(CollectionLessons.LeanList()).IsEqualTo(3);

    /// <summary>The Rx collection accepts the same additions in its separate namespace.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReactiveList_AppendsRange() =>
        await Assert.That(CollectionLessons.ReactiveList()).IsEqualTo(3);

    /// <summary>Bad quality does not replace the latest accepted telemetry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Telemetry_UsesLatestGoodReading() =>
        await Assert.That(CollectionLessons.Telemetry().Single().Value).IsEqualTo(23);

    /// <summary>Reconnect duplicates and late readings cannot overwrite the newer sample.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PreserveLatestSequence_RejectsDuplicateAndLateData() =>
        await Assert.That(CollectionLessons.PreserveLatestSequence([
            new("temperature", 23, true, 3), new("temperature", 19, true, 1),
            new("temperature", 99, true, 3), new("temperature", 0, false, 4)])).IsEqualTo(23);

    /// <summary>Disposing the collection subscription stops downstream notifications.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeanDetach_StopsNotifications() =>
        await Assert.That(CollectionLessons.LeanDetach()).IsEqualTo(0);

    /// <summary>The BCL observer forwards values and failures, then accepts completion.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Observer_ForwardsValuesAndFailure()
    {
        var latest = 0;
        var observer = new ActionObserver<int>(value => latest = value);
        observer.OnNext(7);
        observer.OnCompleted();
        await Assert.That(latest).IsEqualTo(7);
        await Assert.That(() => observer.OnError(new InvalidOperationException("transport failed"))).Throws<InvalidOperationException>();
    }
}
