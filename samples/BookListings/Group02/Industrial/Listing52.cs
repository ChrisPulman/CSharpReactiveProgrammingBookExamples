using ReactiveList.Reactive.Collections;

namespace BookListings.Industrial;
public sealed record CurrentValue(string DeviceId, string Point, object? Value, string Quality, DateTimeOffset SourceTime);
public static class Listing52
{
    public static int Run()
    {
        using var values = new QuaternaryDictionary<string, CurrentValue>();
        values.AddValueIndex("ByDevice", static value => value.DeviceId);
        values.AddValueIndex("ByQuality", static value => value.Quality);
        values.AddOrUpdate("pump-1:temperature", new CurrentValue("pump-1", "temperature", 72.4, "Good", DateTimeOffset.UtcNow));
        var initial = values.GetValuesBySecondaryIndex("ByQuality", "Good").Count();
        values.AddOrUpdate("pump-1:temperature", new CurrentValue("pump-1", "temperature", 72.4, "Stale", DateTimeOffset.UtcNow));
        var oldQuality = values.GetValuesBySecondaryIndex("ByQuality", "Good").Count();
        var pumpValues = values.GetValuesBySecondaryIndex("ByDevice", "pump-1").Count();
        return initial + pumpValues - oldQuality;
    }
}
