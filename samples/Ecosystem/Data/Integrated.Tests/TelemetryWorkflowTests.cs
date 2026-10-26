using Book.Data;
using Book.Data.Integrated;
using System.Text.Json;
using Book.Data.IoT;
using IoT.Driver.Core;

public sealed class TelemetryWorkflowTests
{
    /// <summary>Simulator readback crosses quality, cache, history, MQTT and screen boundaries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Timeout(30000)]
    public async Task RunAsync_RetainsGoodStateAcrossFailure(CancellationToken cancellationToken)
    {
        var result = await TelemetryWorkflow.RunAsync(cancellationToken);
        var message = JsonSerializer.Deserialize<Reading>(result.Delivery.Payload);
        await Assert.That(message!.Value).IsEqualTo(1450);
        await Assert.That(result.HistoryCount).IsEqualTo(1);
        await Assert.That(result.Screen).Contains("transport offline");
    }

    /// <summary>Cancellation prevents a new acquisition session.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RunAsync_PreCanceledTokenStopsAcquisition()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.That(async () => { await TelemetryWorkflow.RunAsync(cancellation.Token); }).Throws<OperationCanceledException>();
    }

    /// <summary>A failed write does not produce a published measurement.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RunAsync_WriteFailureStopsPublication()
    {
        var pump = new PumpSimulator();
        pump.Client.Script.Enqueue(SimulatorOperationKind.Write, SimulatorOutcome.Failure("write rejected"));
        await Assert.That(async () => { await TelemetryWorkflow.RunAsync(CancellationToken.None, pump); }).Throws<InvalidOperationException>();
    }

    /// <summary>A failed initial read never becomes a successful zero-speed value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RunAsync_InitialReadFailureStopsPublication()
    {
        var pump = new PumpSimulator();
        pump.Client.Script.Enqueue(SimulatorOperationKind.Read, SimulatorOutcome.Failure("read rejected"));
        await Assert.That(async () => { await TelemetryWorkflow.RunAsync(CancellationToken.None, pump); }).Throws<InvalidOperationException>();
    }
}
