using DynamicData;
using DynamicData.Binding;
using FactoryScope.Application.Services;
using FactoryScope.Domain.Models;
using ReactiveUI;
using System.Collections.ObjectModel;
using RxVoid = ReactiveUI.Primitives.RxVoid;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;

namespace FactoryScope.Application.ViewModels;

public sealed class DashboardViewModel : ReactiveObject, IDisposable
{
    private readonly SourceCache<DeviceHealth, string> devices = new(x => x.DeviceId);
    private readonly SourceCache<AlarmRecord, string> alarms = new(x => x.AlarmId);
    private readonly MultipleDisposable disposables = new();
    private string filterText = string.Empty;
    private readonly ObservableAsPropertyHelper<int> onlineDeviceCount;
    private readonly ObservableAsPropertyHelper<int> staleDeviceCount;
    private readonly ObservableAsPropertyHelper<int> activeAlarmCount;

    public DashboardViewModel(IDeviceTelemetrySource telemetrySource, ICommandPublisher commandPublisher, ISequencer? uiSequencer = null)
    {
        uiSequencer ??= CurrentThreadSequencer.Instance;
        ReadOnlyObservableCollection<DeviceRowViewModel> deviceRows;
        ReadOnlyObservableCollection<AlarmRowViewModel> alarmRows;

        disposables.Add(
            devices.Connect()
                .Filter(this.WhenAnyValue(x => x.FilterText)
                    .Select(BuildDeviceFilter))
                .Transform(device => new DeviceRowViewModel(device))
                .ObserveOn(uiSequencer)
                .Bind(out deviceRows)
                .DisposeMany()
                .SubscribePrimitives());

        disposables.Add(
            alarms.Connect()
                .Filter(alarm => alarm.IsActive)
                .Transform(alarm => new AlarmRowViewModel(alarm))
                .ObserveOn(uiSequencer)
                .SortAndBind(out alarmRows, SortExpressionComparer<AlarmRowViewModel>.Descending(x => x.RaisedAt))
                .DisposeMany()
                .SubscribePrimitives());

        DeviceRows = deviceRows;
        ActiveAlarms = alarmRows;

        disposables.Add(telemetrySource.ObserveHealth().SubscribePrimitives(devices.AddOrUpdate));
        disposables.Add(telemetrySource.ObserveAlarms().SubscribePrimitives(alarms.AddOrUpdate));

        onlineDeviceCount = devices.Connect()
            .QueryWhenChanged(query => query.Items.Count(x => x.IsOnline && !x.IsStale))
            .ObserveOn(uiSequencer).ToProperty(this, x => x.OnlineDeviceCount);
        disposables.Add(onlineDeviceCount);

        staleDeviceCount = devices.Connect()
            .QueryWhenChanged(query => query.Items.Count(x => x.IsStale))
            .ObserveOn(uiSequencer).ToProperty(this, x => x.StaleDeviceCount);
        disposables.Add(staleDeviceCount);

        activeAlarmCount = alarms.Connect()
            .QueryWhenChanged(query => query.Items.Count(x => x.IsActive))
            .ObserveOn(uiSequencer).ToProperty(this, x => x.ActiveAlarmCount);
        disposables.Add(activeAlarmCount);

        RestartDevice = ReactiveCommand.CreateFromTask<string>(
            deviceId => commandPublisher.PublishRestartAsync(deviceId));
        disposables.Add(RestartDevice);

        AcknowledgeAlarm = ReactiveCommand.CreateFromTask<string>(async alarmId =>
        {
            await commandPublisher.AcknowledgeAlarmAsync(alarmId);
            var existing = alarms.Lookup(alarmId);
            if (existing.HasValue)
            {
                alarms.AddOrUpdate(existing.Value with { IsActive = false, ClearedAt = DateTimeOffset.UtcNow });
            }
        });
        disposables.Add(AcknowledgeAlarm);
    }

    public string FilterText
    {
        get => filterText;
        set => this.RaiseAndSetIfChanged(ref filterText, value);
    }

    public ReadOnlyObservableCollection<DeviceRowViewModel> DeviceRows { get; }
    public ReadOnlyObservableCollection<AlarmRowViewModel> ActiveAlarms { get; }
    public int OnlineDeviceCount => onlineDeviceCount.Value;
    public int StaleDeviceCount => staleDeviceCount.Value;
    public int ActiveAlarmCount => activeAlarmCount.Value;
    public ReactiveCommand<string, RxVoid> RestartDevice { get; }
    public ReactiveCommand<string, RxVoid> AcknowledgeAlarm { get; }

    public void Dispose()
    {
        disposables.Dispose();
        devices.Dispose();
        alarms.Dispose();
    }

    private static Func<DeviceHealth, bool> BuildDeviceFilter(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return _ => true;
        }

        return device => device.DeviceId.Contains(text, StringComparison.OrdinalIgnoreCase)
            || device.StatusText.Contains(text, StringComparison.OrdinalIgnoreCase);
    }
}






