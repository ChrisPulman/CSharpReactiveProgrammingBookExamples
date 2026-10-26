using ReactiveUI.Reactive;
using System;
using System.Reactive;
using System.Reactive.Linq;
namespace BookListings.Listing4;

public sealed class DeviceEditorViewModel : ReactiveObject, IDisposable
{
    private string deviceName = string.Empty;
    private bool isConnected;
    private readonly ObservableAsPropertyHelper<bool> canSave;
    private readonly ObservableAsPropertyHelper<string> statusText;

    public void Dispose() { Save.Dispose(); canSave.Dispose(); statusText.Dispose(); }
    public string DeviceName
    {
        get => deviceName;
        set => this.RaiseAndSetIfChanged(ref deviceName, value);
    }

    public bool IsConnected
    {
        get => isConnected;
        set => this.RaiseAndSetIfChanged(ref isConnected, value);
    }

    public bool CanSave => canSave.Value;
    public string StatusText => statusText.Value;

    public ReactiveCommand<Unit, Unit> Save { get; }

    public DeviceEditorViewModel()
    {
        var canSaveObservable = this.WhenAnyValue(x => x.DeviceName, x => x.IsConnected,
            (name, connected) => connected && !string.IsNullOrWhiteSpace(name));

        canSaveObservable
            .ToProperty(this, x => x.CanSave, out canSave);

        this.WhenAnyValue(x => x.IsConnected)
            .Select(connected => connected ? "Online" : "Offline")
            .ToProperty(this, x => x.StatusText, out statusText);

        Save = ReactiveCommand.Create(() =>
        {
            Console.WriteLine($"Saving {DeviceName}");
        }, canSaveObservable, outputScheduler: System.Reactive.Concurrency.ImmediateScheduler.Instance);
    }
}
