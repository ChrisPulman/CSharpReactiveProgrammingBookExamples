using DynamicData;

namespace BookListings.Group02.State;

public sealed record DeviceSnapshot(
    string Id, string Area, double Value, bool GoodQuality, DateTimeOffset Timestamp);

public sealed class DeviceStateStore : IDisposable
{
    private readonly SourceCache<DeviceSnapshot, string> _devices =
        new(static snapshot => snapshot.Id);

    public IObservable<IChangeSet<DeviceSnapshot, string>> Changes => _devices.Connect();

    public void ApplyBatch(IEnumerable<DeviceSnapshot> snapshots) =>
        _devices.Edit(updater => updater.AddOrUpdate(snapshots));

    public void Dispose() => _devices.Dispose();
}
