using DynamicData;
using DynamicData.Binding;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
namespace BookListings.Core;

public sealed record DeviceTelemetry(string DeviceId, bool IsOnline, DateTimeOffset LastSeenUtc);
public sealed class OnlineDeviceProjection : IDisposable
{
    private readonly SourceCache<DeviceTelemetry, string> devices = new(device => device.DeviceId);
    private readonly IDisposable subscription;
    public ReadOnlyObservableCollection<DeviceTelemetry> OnlineDevices { get; }
    public OnlineDeviceProjection(System.Reactive.Concurrency.IScheduler? scheduler = null)
    {
        subscription = devices.Connect().Filter(device => device.IsOnline)
            .ObserveOn(scheduler ?? System.Reactive.Concurrency.ImmediateScheduler.Instance)
            .SortAndBind(out var rows, SortExpressionComparer<DeviceTelemetry>.Descending(device => device.LastSeenUtc))
            .Subscribe();
        OnlineDevices = rows;
    }
    public void AddOrUpdate(DeviceTelemetry device) => devices.AddOrUpdate(device);
    public void Dispose() { subscription.Dispose(); devices.Dispose(); }
}

public sealed record DeviceState(string DeviceId);
public sealed class DeviceRowViewModel(DeviceState device) : IDisposable
{
    public DeviceState Device { get; } = device;
    public bool IsDisposed { get; private set; }
    public void Dispose() => IsDisposed = true;
}
public sealed class DeviceRows : IDisposable
{
    private readonly SourceCache<DeviceState, string> devices = new(device => device.DeviceId);
    private readonly IDisposable subscription;
    public ReadOnlyObservableCollection<DeviceRowViewModel> Rows { get; }
    public DeviceRows()
    {
        subscription = devices.Connect().Transform(device => new DeviceRowViewModel(device))
            .DisposeMany().Bind(out var rows).Subscribe();
        Rows = rows;
    }
    public void Add(DeviceState device) => devices.AddOrUpdate(device);
    public void Remove(string id) => devices.RemoveKey(id);
    public void Dispose() { subscription.Dispose(); devices.Dispose(); }
}

