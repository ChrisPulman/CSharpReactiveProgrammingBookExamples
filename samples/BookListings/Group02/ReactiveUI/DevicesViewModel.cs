using System.Collections.ObjectModel;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;

using ReactiveUI.Reactive;

namespace BookListings.ReactiveExamples;

public sealed record DeviceSnapshot(string Id, string Name, bool IsVisible);
public sealed class DeviceRowViewModel(DeviceSnapshot device) : IDisposable
{
    public string Id { get; } = device.Id;
    public string Name { get; } = device.Name;
    public bool IsDisposed { get; private set; }
    public void Dispose() => IsDisposed = true;
}

public sealed class DevicesViewModel : ReactiveObject, IDisposable
{
    private readonly SourceCache<DeviceSnapshot, string> _devices = new(static device => device.Id);
    private readonly IDisposable _subscription;
    private readonly ReadOnlyObservableCollection<DeviceRowViewModel> _rows;
    public DevicesViewModel(IScheduler? scheduler = null)
    {
        _subscription = _devices.Connect()
            .Filter(static device => device.IsVisible)
            .Transform(static device => new DeviceRowViewModel(device))
            .DisposeMany()
            .ObserveOn(scheduler ?? RxSchedulers.MainThreadScheduler)
            .SortAndBind(out _rows, SortExpressionComparer<DeviceRowViewModel>.Ascending(row => row.Name))
            .Subscribe();
    }
    public ReadOnlyObservableCollection<DeviceRowViewModel> Rows => _rows;
    public void ApplySnapshot(IEnumerable<DeviceSnapshot> devices) => _devices.Edit(updater =>
    {
        updater.Clear();
        updater.AddOrUpdate(devices);
    });
    public void Upsert(DeviceSnapshot device) => _devices.AddOrUpdate(device);
    public void Dispose() { _subscription.Dispose(); _devices.Dispose(); }
}

