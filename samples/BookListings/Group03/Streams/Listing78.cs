using DynamicData;
using DynamicData.Binding;
using System.Collections.ObjectModel;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.Streams;

public sealed class DeviceTable : IDisposable
{
    private readonly SourceCache<DeviceReading, string> devices = new(static reading => reading.DeviceId);
    private readonly IDisposable connection;
    public ReadOnlyObservableCollection<DeviceRow> Rows { get; }

    public DeviceTable(IScheduler uiScheduler)
    {
        connection = devices.Connect()
            .Filter(static reading => reading.IsOnline)
            .Transform(static reading => new DeviceRow(reading))
            .DisposeMany()
            .ObserveOn(uiScheduler)
            .SortAndBind(out var rows,
                SortExpressionComparer<DeviceRow>.Descending(row => row.LastSeenUtc))
            .Subscribe();
        Rows = rows;
    }
    public void Update(DeviceReading reading) => devices.AddOrUpdate(reading);
    public void Remove(string deviceId) => devices.RemoveKey(deviceId);
    public void Dispose()
    {
        connection.Dispose();
        devices.Dispose();
    }
}
