using DynamicData;
using System.Reactive.Linq;

namespace BookListings.Group02.State;

public class DeviceStateStoreTests
{
    [Test]
    public async Task ApplyBatch_UpdatedIdentity_PublishesOneAtomicChangeSet()
    {
        using var store = new DeviceStateStore();
        var batches = new List<IChangeSet<DeviceSnapshot, string>>();
        using var subscription = store.Changes.Subscribe(batches.Add);
        var now = DateTimeOffset.UnixEpoch;
        store.ApplyBatch([
            new("press", "cell1", 20, true, now),
            new("pump", "cell1", 30, true, now)]);
        await Assert.That(batches.Count).IsEqualTo(1);
        await Assert.That(batches[0].Adds).IsEqualTo(2);
        store.ApplyBatch([new("press", "cell1", 21, true, now.AddSeconds(1))]);
        await Assert.That(batches.Count).IsEqualTo(2);
        await Assert.That(batches[1].Updates).IsEqualTo(1);
        await Assert.That(batches[1].Single().Current.Value).IsEqualTo(21);
        Console.WriteLine("listing43: two adds in one batch; identity press updated to 21");
    }
}
