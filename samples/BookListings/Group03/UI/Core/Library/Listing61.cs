using DynamicData;
using DynamicData.Binding;
using System.Collections.ObjectModel;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.UI;

public sealed record DeviceRow(string DeviceId, bool IsOnline, DateTimeOffset LastSeenUtc);
public sealed record DeviceEvent(string Id);

public sealed class DeviceRows : IDisposable
{
    private readonly SourceCache<DeviceRow, string> _devices = new(row => row.DeviceId);
    private readonly IDisposable _connection;
    public ReadOnlyObservableCollection<DeviceRow> Rows { get; }
    public DeviceRows(IScheduler uiScheduler)
    {
        _connection = _devices.Connect().Filter(row => row.IsOnline)
            .ObserveOn(uiScheduler)
            .SortAndBind(out var rows, SortExpressionComparer<DeviceRow>.Descending(row => row.LastSeenUtc))
            .Subscribe();
        Rows = rows;
    }
    public void Update(DeviceRow row) => _devices.AddOrUpdate(row);
    public static IObservable<IChangeSet<DeviceEvent, string>> BoundedEvents(
        IObservable<DeviceEvent> events, IScheduler scheduler) =>
        events.ToObservableChangeSet(item => item.Id,
            expireAfter: _ => TimeSpan.FromMinutes(10), limitSizeTo: 10_000, scheduler: scheduler);
    public void Dispose() { _connection.Dispose(); _devices.Dispose(); }
}
