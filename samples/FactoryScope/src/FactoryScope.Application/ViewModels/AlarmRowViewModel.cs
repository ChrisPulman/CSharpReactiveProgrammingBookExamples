using FactoryScope.Domain.Models;
using ReactiveUI;

namespace FactoryScope.Application.ViewModels;

public sealed class AlarmRowViewModel : ReactiveObject
{
    public AlarmRowViewModel(AlarmRecord alarm)
    {
        AlarmId = alarm.AlarmId;
        DeviceId = alarm.DeviceId;
        Severity = alarm.Severity;
        Message = alarm.Message;
        RaisedAt = alarm.RaisedAt;
        IsActive = alarm.IsActive;
        ClearedAt = alarm.ClearedAt;
    }

    public string AlarmId { get; }
    public string DeviceId { get; }
    public string Severity { get; }
    public string Message { get; }
    public DateTimeOffset RaisedAt { get; }
    public bool IsActive { get; }
    public DateTimeOffset? ClearedAt { get; }
}
