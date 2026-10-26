using Hosting.Core;
using Microsoft.Extensions.DependencyInjection;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;

public sealed class DeviceSessionTests
{
    /// <summary>Checks that the host starts and stops the same singleton used by consumers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostLifetime_DisconnectsSingletonExactlyOnce()
    {
        using var host = Composition.Build();
        var device = host.Services.GetRequiredService<DeviceSession>();
        await host.StartAsync();
        await Assert.That(device.Connected).IsTrue();
        await host.StopAsync();
        await device.StopAsync(CancellationToken.None);
        await Assert.That(device.Connected).IsFalse();
        await Assert.That(device.DisconnectCount).IsEqualTo(1);
    }

    /// <summary>Checks inclusive alarm limits and explicit bad-quality rendering.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_AlarmAndQuality_AreExplicit()
    {
        var device = new DeviceSession();
        await Assert.That(device.Read(80).StatusText).IsEqualTo("High alarm");
        await Assert.That(device.Read(79).StatusText).IsEqualTo("Normal");
        await Assert.That(device.Read(null, false).StatusText).IsEqualTo("Bad quality");
        await Assert.That(device.Read(85).DisplayText).IsEqualTo("85 °C");
    }

    /// <summary>Checks that a cancelled startup never claims a device connection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Start_Cancelled_RemainsDisconnected()
    {
        var device = new DeviceSession();
        await Assert.That(async () => await device.StartAsync(new CancellationToken(true))).Throws<OperationCanceledException>();
        await Assert.That(device.Connected).IsFalse();
    }
}
