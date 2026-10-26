using FactoryScope.Domain.Models;

namespace FactoryScope.Application.Services;

public interface IDeviceTelemetrySource
{
    IObservable<DeviceTelemetry> ObserveTelemetry();
    IObservable<DeviceHealth> ObserveHealth();
    IObservable<AlarmRecord> ObserveAlarms();
}
