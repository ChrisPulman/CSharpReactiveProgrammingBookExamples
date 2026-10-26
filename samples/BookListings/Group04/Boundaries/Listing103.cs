using CP.Primitives.Collections;
using CP.Primitives.Views;
using ReactiveUI.Primitives.Concurrency;
using System.Collections.ObjectModel;

public sealed record DeviceSnapshot(string Tag, string Area, double Value);

public sealed class DeviceCache : IDisposable
{
    private readonly QuaternaryDictionary<string, DeviceSnapshot> _devices = new();
    private readonly SecondaryIndexReactiveView<string, DeviceSnapshot> _view;

    public DeviceCache(ISequencer uiSequencer)
    {
        _devices.AddValueIndex("Area", static snapshot => snapshot.Area);
        // Use the UI sequencer and access the collection on its thread.
        // Even zero throttle delivers updates asynchronously.
        _view = _devices.CreateViewBySecondaryIndex("Area", "Packaging", uiSequencer, throttleMs: 0)
            .ToProperty(out ReadOnlyObservableCollection<DeviceSnapshot> items);
        PackagingDevices = items;
    }

    public ReadOnlyObservableCollection<DeviceSnapshot> PackagingDevices { get; }
    public void Upsert(DeviceSnapshot snapshot)
    {
        _devices.AddOrUpdate(snapshot.Tag, snapshot);
    }
    public void Dispose() { _view.Dispose(); _devices.Dispose(); }
}

