using FactoryScope.Infrastructure.Services;
using FactoryScope.Infrastructure.Simulation;
using ReactiveUI.Primitives;

var source = new SimulatedTelemetrySource(new SystemClock());

using var telemetrySub = source.ObserveTelemetry()
    .SubscribePrimitives(t => Console.WriteLine($"{t.Timestamp:O} {t.DeviceId} {t.MetricName}={t.Value:F2}"));

using var alarmSub = source.ObserveAlarms()
    .SubscribePrimitives(a => Console.WriteLine($"ALARM {a.AlarmId} {a.DeviceId} {a.Severity}"));

Console.WriteLine("Simulator running. Press Enter to exit.");
if (args is ["--demo-seconds", var durationText] && int.TryParse(durationText, out var seconds) && seconds > 0)
{
    await Task.Delay(TimeSpan.FromSeconds(seconds));
}
else
{
    Console.ReadLine();
}

