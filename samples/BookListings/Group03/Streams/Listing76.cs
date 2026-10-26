using System.Reactive.Linq;

namespace BookListings.Streams;

public static class SnapshotStreams
{
    public static IObservable<DeviceSnapshot> Create(IObservable<RawMessage> rawMessages) => rawMessages
        .Select(static message => DeviceSnapshot.Parse(message.Payload))
        .Where(static snapshot => snapshot.IsUsable)
        .DistinctUntilChanged(static snapshot => (snapshot.DeviceId, snapshot.Sequence, snapshot.Value))
        .Publish()
        .RefCount();
}
