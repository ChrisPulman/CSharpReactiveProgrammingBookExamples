using System.Reactive.Concurrency;
using PrimitiveDictionary = ReactiveList.Collections.QuaternaryDictionary<string, BookListings.Collections.UserSession>;
using ReactiveDictionary = ReactiveList.Reactive.Collections.QuaternaryDictionary<string, BookListings.Collections.UserSession>;

namespace BookListings.Collections;

public sealed record UserSession(int UserId, string Region);

public static class SessionIndexes
{
    public static string[] FindSessions()
    {
        using var primitive = new PrimitiveDictionary();
        primitive.AddValueIndex("ByUserId", static session => session.UserId);
        primitive.AddOrUpdate("abc", new UserSession(42, "EMEA"));
        using var sessions = new ReactiveDictionary();
        sessions.AddValueIndex("ByUserId", static session => session.UserId);
        sessions.AddValueIndex("ByRegion", static session => session.Region);
        using var userView = sessions.CreateViewBySecondaryIndex(
            indexName: "ByUserId", key: 42, scheduler: ImmediateScheduler.Instance, throttleMs: 0);
        sessions.AddOrUpdate("abc", new UserSession(42, "EMEA"));
        userView.Refresh();
        return userView.Select(static session => session.Region).ToArray();
    }
}

public sealed class SessionIndexTests
{
    [Test]
    public async Task Listing92_SecondaryIndexTracksReplacement()
    {
        await Assert.That(SessionIndexes.FindSessions().Single()).IsEqualTo("EMEA");
        // The primitives package exposes indexed lookup without Rx scheduling.
        using var primitive = new PrimitiveDictionary();
        primitive.AddValueIndex("ByUserId", static session => session.UserId);
        primitive.AddOrUpdate("abc", new UserSession(42, "EMEA"));
        await Assert.That(primitive.GetValuesBySecondaryIndex("ByUserId", 42).Count()).IsEqualTo(1);

        // The reactive package adds an IScheduler-based live view.
        using var sessions = new ReactiveDictionary();
        sessions.AddValueIndex("ByUserId", static session => session.UserId);
        sessions.AddValueIndex("ByRegion", static session => session.Region);
        using var userView = sessions.CreateViewBySecondaryIndex(
            indexName: "ByUserId", key: 42, scheduler: ImmediateScheduler.Instance, throttleMs: 0);
        sessions.AddOrUpdate("abc", new UserSession(42, "EMEA"));
        userView.Refresh();
        await Assert.That(userView.Count).IsEqualTo(1);
        sessions.AddOrUpdate("abc", new UserSession(7, "APAC"));
        userView.Refresh();
        await Assert.That(userView.Count).IsEqualTo(0);
        await Assert.That(sessions.GetValuesBySecondaryIndex("ByRegion", "APAC").Count()).IsEqualTo(1);
    }
}
