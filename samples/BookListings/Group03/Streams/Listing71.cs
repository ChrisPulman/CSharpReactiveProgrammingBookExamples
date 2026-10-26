using System.Reactive.Linq;

namespace BookListings.Streams;

public static class DeviceRows
{
    public static IObservable<DeviceRow> Observe(IObservable<DeviceReading> readings) => readings
        .DistinctUntilChanged(static reading => (reading.DeviceId, reading.Value, reading.LastSeenUtc))
        .Select(static reading => new DeviceRow(reading.DeviceId, reading.DeviceId, reading.Value, reading.LastSeenUtc));
}
