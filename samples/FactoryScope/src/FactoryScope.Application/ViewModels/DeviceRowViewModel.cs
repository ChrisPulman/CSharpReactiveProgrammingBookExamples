using FactoryScope.Domain.Models;
using ReactiveUI;

namespace FactoryScope.Application.ViewModels;

public sealed class DeviceRowViewModel : ReactiveObject
{
    public DeviceRowViewModel(DeviceHealth health)
    {
        DeviceId = health.DeviceId;
        StatusText = health.StatusText;
        IsOnline = health.IsOnline;
        IsStale = health.IsStale;
        LastUpdated = health.LastUpdated;
    }

    public string DeviceId { get; }
    public string StatusText { get; }
    public bool IsOnline { get; }
    public bool IsStale { get; }
    public DateTimeOffset LastUpdated { get; }
}
