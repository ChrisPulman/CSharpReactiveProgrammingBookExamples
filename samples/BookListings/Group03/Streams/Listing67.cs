using ReactiveList.Reactive.Collections;
using System.Reactive.Concurrency;

namespace BookListings.Streams;

public static class DeviceIndexes
{
    public static QuaternaryDictionary<string, DeviceSnapshot> Create()
    {
        var index = new QuaternaryDictionary<string, DeviceSnapshot>();
        index.AddValueIndex("BySite", snapshot => snapshot.Site);
        index.AddValueIndex("ByLine", snapshot => snapshot.Line);
        index.AddValueIndex("ByCell", snapshot => snapshot.Cell);
        return index;
    }

    public static void Demonstrate(DeviceSnapshot snapshot, IScheduler scheduler)
    {
        var index = Create();
        index.AddOrUpdate(snapshot.DeviceId, snapshot);
        IEnumerable<DeviceSnapshot> manchesterDevices =
            index.GetValuesBySecondaryIndex("BySite", "manchester");
        Console.WriteLine($"Manchester devices: {manchesterDevices.Count()}");
        using var siteView = index.CreateViewBySecondaryIndex<string>(
            indexName: "BySite", key: "manchester", scheduler: scheduler, throttleMs: 50);
    }
}
