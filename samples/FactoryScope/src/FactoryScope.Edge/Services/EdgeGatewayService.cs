using FactoryScope.Application.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;

namespace FactoryScope.Edge.Services;

public sealed class EdgeGatewayService : IHostedService, IDisposable
{
    private static readonly Meter Meter = new("FactoryScope.Edge");
    private static readonly Counter<long> TelemetryCounter = Meter.CreateCounter<long>("factoryscope.edge.telemetry.received");
    private static readonly Counter<long> AlarmCounter = Meter.CreateCounter<long>("factoryscope.edge.alarms.received");

    private readonly IDeviceTelemetrySource telemetrySource;
    private readonly ILogger<EdgeGatewayService> logger;
    private readonly MultipleDisposable disposables = new();
    private readonly Stopwatch uptime = new();

    public EdgeGatewayService(IDeviceTelemetrySource telemetrySource, ILogger<EdgeGatewayService> logger)
    {
        this.telemetrySource = telemetrySource;
        this.logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        uptime.Start();

        disposables.Add(
            telemetrySource.ObserveTelemetry()
                .SubscribePrimitives(telemetry =>
                {
                    TelemetryCounter.Add(1);
                    logger.LogInformation(
                        "Telemetry {DeviceId} {Metric}={Value}",
                        telemetry.DeviceId,
                        telemetry.MetricName,
                        telemetry.Value);
                }));

        disposables.Add(
            telemetrySource.ObserveAlarms()
                .SubscribePrimitives(alarm =>
                {
                    AlarmCounter.Add(1);
                    logger.LogWarning(
                        "Alarm {AlarmId} {Severity} {DeviceId} Active={IsActive}",
                        alarm.AlarmId,
                        alarm.Severity,
                        alarm.DeviceId,
                        alarm.IsActive);
                }));

        logger.LogInformation("Edge gateway started");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        uptime.Stop();
        logger.LogInformation("Edge gateway stopped after {Seconds}s", uptime.Elapsed.TotalSeconds);
        disposables.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose() => disposables.Dispose();
}
