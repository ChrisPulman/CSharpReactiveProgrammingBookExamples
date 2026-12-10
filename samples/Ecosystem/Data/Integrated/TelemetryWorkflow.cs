using Book.Data.IoT;
using Book.Mqtt;
using DynamicData;
using IoT.Driver.Core;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text.Json;

namespace Book.Data.Integrated;

public sealed record WorkflowResult(string Screen, Delivery Delivery, int HistoryCount);

public static class TelemetryWorkflow
{
    public static async Task<WorkflowResult> RunAsync(CancellationToken cancellationToken, PumpSimulator? simulator = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var pump = simulator ?? new PumpSimulator();
        var write = await pump.Client.WriteAsync(pump.Speed, 1450, cancellationToken);
        if (!write.Succeeded) throw new InvalidOperationException(write.Error);
        var read = await pump.Client.ReadAsync(pump.Speed, cancellationToken);
        if (!read.Succeeded) throw new InvalidOperationException(read.Error);
        using var measurements = new Subject<Reading>();
        using var current = new SourceCache<Reading, string>(r => r.Tag);
        using var history = new global::ReactiveList.Collections.ReactiveList<Reading>();
        using var accepted = measurements.Where(r => r.Good).Subscribe(r =>
        {
            current.AddOrUpdate(r);
            history.Add(r);
        });
        measurements.OnNext(new Reading(pump.Speed.Name, read.Value, true, 1));
        // A scripted transport error becomes quality, never an invented zero-speed reading.
        pump.Client.Script.Enqueue(SimulatorOperationKind.Read, SimulatorOutcome.Failure("offline"));
        var failedRead = await pump.Client.ReadAsync(pump.Speed, cancellationToken);
        measurements.OnNext(new Reading(pump.Speed.Name, 0, failedRead.Succeeded, 2));
        measurements.OnCompleted();
        var latest = current.Items.Single();
        var delivery = await Loopback.RunAsync(JsonSerializer.Serialize(latest), cancellationToken);
        // A console screen projection; desktop binding must dispatch this work on its UI scheduler.
        var screen = $"{latest.Tag}: {latest.Value} rpm (last good; transport offline)";
        return new WorkflowResult(screen, delivery, history.Count);
    }
}
