using Book.Data.IoT;
using IoT.Driver.Core;
using TUnit.Assertions;
using TUnit.Core;

public sealed class PumpTests
{
    [Test]
    public async Task TypedWriteRoundTripsAndInjectedFaultDoesNotOverwriteMemory()
    {
        var pump = new PumpSimulator();
        await Assert.That((await pump.Client.WriteAsync(pump.Speed, 1450, CancellationToken.None)).Succeeded).IsTrue();
        await Assert.That((await pump.Client.ReadAsync(pump.Speed, CancellationToken.None)).Value).IsEqualTo(1450);
        pump.Client.Script.Enqueue(SimulatorOperationKind.Write, SimulatorOutcome.Failure("offline"));
        var rejected = await pump.Client.WriteAsync(pump.Speed, 999, CancellationToken.None);
        await Assert.That(rejected.Succeeded).IsFalse();
        await Assert.That(rejected.Error).IsEqualTo("offline");
        await Assert.That((await pump.Client.ReadAsync(pump.Speed, CancellationToken.None)).Value).IsEqualTo(1450);
    }

    [Test]
    public async Task UnknownLogicalNameReturnsFailure()
    {
        var pump = new PumpSimulator();
        var result = await pump.Client.ReadAsync("Pump.Unknown", CancellationToken.None);
        await Assert.That(result.Succeeded).IsFalse();
    }
}
