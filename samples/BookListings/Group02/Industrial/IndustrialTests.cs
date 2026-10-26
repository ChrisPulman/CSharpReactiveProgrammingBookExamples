global using TUnit.Core;
global using TUnit.Assertions;

using System.Reactive.Linq;
namespace BookListings.Industrial;
public class IndustrialTests
{
    [Test] public async Task Listing36_LoopbackReception() => await Assert.That(await Listing36.RunAsync()).IsEqualTo("OK\n");
    [Test] public async Task Listing38_MqttWildcardDelivery() => await Assert.That(await Listing38.RunAsync()).IsEqualTo("21.4");
    [Test] public async Task Listing40_ModbusDeduplication() => await Assert.That(await Listing40.RunAsync()).IsEqualTo((ushort)724);
    [Test] public async Task Listing41_HierarchicalObservation() => await Assert.That(Listing41.Run()).IsEqualTo(28f);
    [Test] public async Task Listing52_SecondaryIndexesMoveOnUpdate() => await Assert.That(Listing52.Run()).IsEqualTo(2);
}

public class DriverLifecycleTests
{
    /// <summary>Verifies fragmented data passes through the production serial receive pipeline.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SerialPortRx_FragmentedReception() =>
        await Assert.That(await Listing36.RunSerialLoopbackAsync()).IsEqualTo("OK\n");

    [Test]
    public async Task SerialPortRx_ClosedStateAndDisposal()
    {
        using var port = new IoT.Driver.Serial.Reactive.SerialPortRx("COM255", 115200);
        using var subscription = port.IsOpenObservable.Subscribe(_ => { });
        await Assert.That(port.IsOpen).IsFalse();
    }

}




